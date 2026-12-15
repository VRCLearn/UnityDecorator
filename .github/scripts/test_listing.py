"""Offline tests for the combined VPM repository."""
import io
import json
import unittest
import zipfile
from unittest.mock import patch

import build_listing as listing
import check_listing


class SuiteTests(unittest.TestCase):
    def setUp(self):
        self.source = json.loads((listing.ROOT / ".github/vpm/source.json").read_text("utf-8"))
        self.bundle = json.loads((listing.ROOT / "package.json").read_text("utf-8"))
        self.versions = {key: value[2:] for key, value in self.bundle["vpmDependencies"].items()}
        self.versions[self.bundle["name"]] = self.bundle["version"]

    def releases(self, url, token):
        repo = url.split("/repos/")[1].split("/releases")[0]
        name, = [key for key, value in self.source["packages"].items() if value == repo]
        version = self.versions.get(name)
        if not version:
            return []
        filename = f"{name}-{version}.zip"
        link = f"https://github.com/{repo}/releases/download/{version}/{filename}"
        return [{"tag_name": version, "assets": [{"name": filename, "browser_download_url": link}]}]

    def download(self, url):
        name = url.split("/")[-1].split("-")[0]
        manifest = self.bundle if name == self.bundle["name"] else {
            "name": name, "displayName": name, "author": self.bundle["author"], "version": self.versions[name]}
        if name not in (self.bundle["name"], "com.vrclearn.vrcicons"):
            manifest["vpmDependencies"] = {"com.vrclearn.vrcicons": ">=1.0.0"}
        stream = io.BytesIO()
        with zipfile.ZipFile(stream, "w") as archive:
            archive.writestr("package.json", json.dumps(manifest))
        return stream.getvalue()

    def index(self):
        with patch.object(listing, "fetch_json", self.releases), patch.object(listing, "fetch_bytes", self.download):
            return listing.make_listing(self.source)

    def test_single_repository(self):
        index = self.index()
        self.assertEqual(set(index["packages"]), set(self.versions))
        self.assertEqual(len(index["packages"]), 6)
        self.assertEqual(list(index["packages"])[-1], "com.vrclearn.vrcicons")
        self.assertEqual(self.source["githubRepos"][-1], "VRCLearn/VRCIcons")
        with patch.object(listing, "fetch_json", self.releases), patch.object(check_listing, "fetch_json", return_value=index):
            self.assertFalse(check_listing.changed(self.source))
            self.versions["com.vrclearn.projectdecorator"] = "1.1.0"
            self.assertTrue(check_listing.changed(self.source))

    def test_bundle_requires_icons_directly(self):
        icons = "com.vrclearn.vrcicons"
        self.assertEqual(self.bundle["vpmDependencies"][icons], ">=1.0.0")
        self.assertEqual(self.bundle["dependencies"], {})
        del self.bundle["vpmDependencies"][icons]
        with self.assertRaisesRegex(ValueError, "Bundle dependencies"):
            self.index()

    def test_each_tool_requires_icons_directly(self):
        packages = self.index()["packages"]
        for name, package in packages.items():
            if name in (self.bundle["name"], "com.vrclearn.vrcicons"):
                continue
            manifest = next(iter(package["versions"].values()))
            with self.subTest(tool=name), patch.dict(manifest, vpmDependencies={}):
                with self.assertRaisesRegex(ValueError, "Missing direct VRCIcons dependency"):
                    listing.validate_bundle(self.source, packages)

    def test_old_icon_pack(self):
        self.versions["com.vrclearn.vrcicons"] = "0.9.0"
        with self.assertRaisesRegex(ValueError, "No release satisfies com.vrclearn.vrcicons"):
            self.index()

    def test_missing_tool(self):
        del self.versions["com.vrclearn.animationdecorator"]
        with self.assertRaisesRegex(ValueError, "No stable"):
            self.index()

    def test_old_hierarchy(self):
        self.versions["com.vrclearn.hierarchydecorator"] = "1.6.0"
        with self.assertRaisesRegex(ValueError, "No release satisfies"):
            self.index()


if __name__ == "__main__":
    unittest.main()
