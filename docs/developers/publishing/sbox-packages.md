---
title: s&box Packages and Workshop
description: Publish a Workshop addon and configure a dedicated server to load it.
order: 3
---

Since s&box **26.12.01**, addon projects can be published to the Steam Workshop and loaded by a dedicated server at startup. This workflow does not require the DXRP addon's **S&box Identifier**.

The Workshop item delivers the addon files. A separate DXRP addon and revision describe content, permissions, configuration and suggestions for a game mode. Attaching the DXRP revision does not install the Workshop item.

## Create the s&box project

1. Open the s&box editor and choose **New Project**.
2. Select an **Addon Project** for assets or [Breen scripts](/docs/developers/breen-scripts).
3. Set the target game to DXRP (`dxura.rp`) when creating the project or in **Project Settings**. Restart the editor if you change the target later.
4. Choose a project name and location. Create it outside the DXRP `game/` checkout unless you are working on the core game.
5. Add your scripts, prefabs, scenes and other assets under source control.
6. Run the project locally and test a clean editor session before publishing. See [Creating a Project](/docs/developers/creating-projects#run-dxrp-from-your-project).

The `.sbproj` describes the s&box project; it is not the DXRP portal addon record. Addon Projects ship gameplay scripts as `.csx`, not compiled C# assemblies. See [Breen Scripts](/docs/developers/breen-scripts).

## Publish the addon

The exact labels can change with the s&box editor:

1. Open the project and choose **Publish...** from the project menu in the editor title bar.
2. In the Workshop Publisher, choose **Create new item** for the first upload or select the existing Workshop item to update it.
3. Set the icon, title, visibility and any applicable addon types. Add a useful changelog for the upload.
4. Review the published content and ensure the scripts, assets and references the addon needs are included, including assets loaded by path.
5. Select **Create item** or **Upload update** and wait for the upload to finish. Open the Workshop page from the publisher and check its details and visibility.

An Addon Project is published as a whole to the Workshop. Publishing an individual asset from the Asset Browser is a separate workflow. See the official [Addon Project guide](https://sbox.game/dev/doc/getting-started/project-types/addon-project), [publishing documentation](https://sbox.game/dev/doc/getting-started/publishing), [map publishing guide](https://sbox.game/learn/facepunch/map-publish), and [ProjectPublisher API reference](https://sbox.game/api/Editor.ProjectPublisher).

Import the addon's `.dxaddon` definition into the DXRP portal, create and test a revision, and attach it to the game mode. See [Publishing Revisions](/docs/developers/publishing/publishing-addons).

## Configure a dedicated server

Find each Workshop item ID in its Steam URL:

```text
https://steamcommunity.com/sharedfiles/filedetails/?id={ID}
```

Collection URLs use the same format. Choose one of these server configuration methods:

### Workshop collection

Pass the collection ID on the server command line:

```text
+host_workshop_collection 3842887665
```

Add or remove items by editing the collection on Steam.

### Workshop configuration file

Alternatively, list item IDs in `config/workshop.json`:

```json
[
    3840940270,
    3828570091
]
```

s&box installs new items and updates automatically when the server starts. Restart the server to pick up changes, and check its logs if an item fails to load. After loading, select the DXRP revision and required content in the game mode, save it and sync the server.

For details, see the official [Workshop for Dedicated Servers](https://sbox.game/dev/doc/networking/dedicated-servers/server-workshop).

## Legacy package mounting

DXRP still supports its older runtime package path. If an addon has an **S&box Identifier**, the game fetches and mounts that `organization.package`; an optional revision **S&box Version** selects `organization.package#version`. This field and version pin do not configure or pin a Steam Workshop item.

## Troubleshooting

If content is missing, verify that the server loaded the Workshop item, the selected DXRP revision contains the content, the game mode includes it, and references match the published assets. If scripts do not run, check the server logs and the published files; see [Breen troubleshooting](/docs/developers/breen-scripts#troubleshooting).
