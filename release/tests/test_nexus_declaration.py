"""The declared Nexus files name the archives of a release and only carry what the API accepts."""

import copy
import json
import tempfile
import unittest
from pathlib import Path

from release.nexus.declaration import DECLARATION, ROOT, read_declaration


def published(data):
    """The shipped declaration once its page exists and its files are uploaded: sample identifiers where it has none."""
    data = copy.deepcopy(data)
    data["page"] = data["page"] or "https://www.nexusmods.com/bloodborne/mods/1"
    data["modId"] = data["modId"] or "11"
    for number, entry in enumerate(data["files"].values(), start=22):
        entry["fileId"] = entry["fileId"] or str(number)
    return data


class DeclarationTests(unittest.TestCase):
    def setUp(self):
        temporary = tempfile.TemporaryDirectory()
        self.addCleanup(temporary.cleanup)
        self.folder = Path(temporary.name)
        self.shipped = published(json.loads(DECLARATION.read_text(encoding="utf-8")))
        for entry in self.shipped["files"].values():
            copied = self.folder / entry["description"]
            copied.parent.mkdir(parents=True, exist_ok=True)
            copied.write_text((ROOT / entry["description"]).read_text(encoding="utf-8"), encoding="utf-8")

    def declare(self, data, file="ready"):
        path = self.folder / "nexus.json"
        path.write_text(json.dumps(data), encoding="utf-8")
        return read_declaration(file, path, self.folder)

    def changed(self, file="ready", **changes):
        data = copy.deepcopy(self.shipped)
        data["files"][file].update(changes)
        return data

    def test_the_shipped_declaration_names_the_archive_of_ready_ps1_and_nothing_else(self):
        ready = read_declaration()
        self.assertEqual(json.loads(DECLARATION.read_text(encoding="utf-8"))["files"].keys(), {"ready"})
        self.assertEqual(ready.archive_name_of("1.2.0"), "bb-guidance-rune-fix-1.2.0-ready-1.09.zip")
        self.assertEqual(ready.display_name_of("1.2.0"), "Guidance Rune Fix 1.2.0 (game 1.09)")
        self.assertEqual(ready.description,
                         (ROOT / "docs/nexus/ready-description.txt").read_text(encoding="utf-8").strip())

    def test_refuses_what_nexus_would_refuse_once_the_archive_is_sent(self):
        description = self.folder / self.shipped["files"]["ready"]["description"]
        for text in ("", "x" * 256):
            description.write_text(text, encoding="utf-8")
            with self.assertRaises(ValueError):
                self.declare(self.shipped)
        with self.assertRaises(ValueError):
            self.declare(self.changed(displayName="x" * 51))

    def test_names_a_file_as_the_upload_form_of_nexus_allows(self):
        for name in ("Guidance Rune Fix {version} — ready", "Guidance Rune Fix {version}: game 1.09"):
            with self.assertRaises(ValueError):
                self.declare(self.changed(displayName=name))
        ready = self.declare(self.changed(displayName="x" * 40 + " {version}"))
        self.assertEqual(ready.display_name_of("1.0.0"), "x" * 40 + " 1.0.0")
        with self.assertRaises(ValueError):
            ready.display_name_of("1.0.0-beta.10")

    def test_refuses_a_page_or_identifiers_that_are_not_nexus_ones(self):
        for data in ({**self.shipped, "page": "https://example.test/mods/1"}, {**self.shipped, "modId": "0"},
                     {**self.shipped, "modId": 11}, self.changed(fileId="12a"), self.changed(fileId=22)):
            with self.assertRaises(ValueError):
                self.declare(data)

    def test_refuses_unknown_fields_and_templates(self):
        for data in ({**self.shipped, "extra": "x"}, self.changed(extra="x"),
                     self.changed(archiveName="../{version}.zip"),
                     *(self.changed(displayName=template) for template in ("{build}", "{0}", "{"))):
            with self.assertRaises(ValueError):
                self.declare(data)

    def with_another_file(self, **changes):
        """The shipped declaration plus a second file, a copy of the main one with its own identifiers."""
        data = copy.deepcopy(self.shipped)
        data["files"]["ready-next"] = {**data["files"]["ready"], "fileId": "33",
                                       "archiveName": "bb-guidance-rune-fix-{version}-ready-next.zip", **changes}
        return data

    def test_a_file_not_uploaded_yet_has_no_file_id_and_is_still_checked(self):
        self.assertIsNone(self.declare(self.changed(fileId=None)).file_id)
        with self.assertRaises(ValueError):
            self.declare(self.with_another_file(displayName="{build}"))

    def test_refuses_a_description_outside_the_repository(self):
        outside = self.folder.parent / f"{self.folder.name}-outside.txt"
        outside.write_text("outside", encoding="utf-8")
        self.addCleanup(outside.unlink)
        for path in (f"../{outside.name}", str(outside), "docs/nexus/missing.txt"):
            with self.assertRaises(ValueError):
                self.declare(self.changed(description=path))

    def test_refuses_two_files_on_the_same_nexus_file_or_archive(self):
        ready = self.shipped["files"]["ready"]
        self.assertEqual(self.declare(self.with_another_file(), "ready-next").file_id, "33")
        for changes in ({"fileId": ready["fileId"]}, {"archiveName": ready["archiveName"]}):
            with self.assertRaises(ValueError):
                self.declare(self.with_another_file(**changes))

    def test_a_mod_without_page_yet_is_checked_without_page_nor_file_ids(self):
        unpublished = copy.deepcopy(self.shipped)
        unpublished.update(page=None, modId=None)
        for entry in unpublished["files"].values():
            entry["fileId"] = None
        ready = self.declare(unpublished)
        self.assertEqual((ready.page, ready.mod_id, ready.file_id), (None, None, None))
        for changes in ({"modId": "11"}, {"page": self.shipped["page"]}):
            with self.assertRaises(ValueError):
                self.declare({**unpublished, **changes})
        uploaded = copy.deepcopy(unpublished)
        uploaded["files"]["ready"]["fileId"] = "22"
        with self.assertRaises(ValueError):
            self.declare(uploaded)

    def test_refuses_an_unknown_file_and_a_declaration_without_the_main_file(self):
        with self.assertRaises(ValueError):
            self.declare(self.shipped, "tool")
        without_main = copy.deepcopy(self.shipped)
        without_main["files"] = {"other": without_main["files"]["ready"]}
        with self.assertRaises(ValueError):
            self.declare(without_main, "other")


if __name__ == "__main__":
    unittest.main()
