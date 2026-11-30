# Xperience by Kentico Labs: Content Item Version Compare

[![Kentico Labs](https://img.shields.io/badge/Kentico_Labs-grey?labelColor=orange&logo=data:image/svg+xml;base64,PHN2ZyBjbGFzcz0ic3ZnLWljb24iIHN0eWxlPSJ3aWR0aDogMWVtOyBoZWlnaHQ6IDFlbTt2ZXJ0aWNhbC1hbGlnbjogbWlkZGxlO2ZpbGw6IGN1cnJlbnRDb2xvcjtvdmVyZmxvdzogaGlkZGVuOyIgdmlld0JveD0iMCAwIDEwMjQgMTAyNCIgdmVyc2lvbj0iMS4xIiB4bWxucz0iaHR0cDovL3d3dy53My5vcmcvMjAwMC9zdmciPjxwYXRoIGQ9Ik05NTYuMjg4IDgwNC40OEw2NDAgMjc3LjQ0VjY0aDMyYzE3LjYgMCAzMi0xNC40IDMyLTMycy0xNC40LTMyLTMyLTMyaC0zMjBjLTE3LjYgMC0zMiAxNC40LTMyIDMyczE0LjQgMzIgMzIgMzJIMzg0djIxMy40NEw2Ny43MTIgODA0LjQ4Qy00LjczNiA5MjUuMTg0IDUxLjIgMTAyNCAxOTIgMTAyNGg2NDBjMTQwLjggMCAxOTYuNzM2LTk4Ljc1MiAxMjQuMjg4LTIxOS41MnpNMjQxLjAyNCA2NDBMNDQ4IDI5NS4wNFY2NGgxMjh2MjMxLjA0TDc4Mi45NzYgNjQwSDI0MS4wMjR6IiAgLz48L3N2Zz4=)](https://github.com/Kentico/.github/blob/main/SUPPORT.md#labs-limited-support) [![CI: Build and Test](https://github.com/Kentico/xperience-by-kentico-content-item-version-compare/actions/workflows/ci.yml/badge.svg)](https://github.com/Kentico/xperience-by-kentico-content-item-version-compare/actions/workflows/ci.yml)

## Description

Xperience by Kentico keeps a version history for content items and can restore from it, but it
cannot show what actually changed between two versions. This extension adds that.

It puts a **Compare versions** entry in a content item's action menu, next to the system's own
*Show version history*. Choosing it opens a side panel to pick two versions, then shows them side
by side, one row per field, with the edits highlighted in place: **added** text green, **removed**
text red and struck through, **replaced** text orange.

![Comparing two versions of a content item](images/comparison.png)

- Compares the current draft against what is published, as well as any two stored versions
- Renders rich text as the editor wrote it, with images, alignment and floats intact, and outlines
  an image that was added, removed or replaced
- Resolves taxonomy terms and linked items to names and thumbnails rather than raw identifiers

Built on Xperience's own admin UI templates, so there is no client-side code to build.

Limitations worth knowing before you install it:

- Only the default content language is compared, whichever language variant you are editing
- Assets are not versioned by Xperience, so a thumbnail always shows the file as it exists now
- Rich text is rendered unsanitised so that it displays as formatted content
- An item that has never been published offers only its draft, and a comparison needs two versions

See the [Usage Guide](./docs/Usage-Guide.md) for the full list.

## Requirements

### Library Version Matrix

| Xperience Version | Library Version |
| ----------------- | --------------- |
| >= 31.11.0        | 1.0.0           |

### Dependencies

- [ASP.NET Core 10.0](https://dotnet.microsoft.com/en-us/download)
- [Xperience by Kentico](https://docs.kentico.com)

## Package Installation

Add the package to your application using the .NET CLI

```powershell
dotnet add package Kentico.Xperience.Labs.ContentItemVersionCompare.Admin
```

## Quick Start

1. Install the package in the web project of your Xperience solution. The admin UI registers
   itself through assembly attributes, so no start-up code is required.
1. Enable content versioning in **Settings → Content → Content versioning** if it is not already
   on. Only versions published after enabling it are recorded.
1. Open a content item in the **Content hub** that has at least two stored versions, open the
   dropdown beside the main action button, and choose **Compare versions**.

To change a default, call `AddContentItemVersionCompare` in `Program.cs`:

```csharp
builder.Services.AddContentItemVersionCompare(options =>
{
    options.ThumbnailVariantName = "Small";
    options.MaxDiffTokens = 800;
});
```

## Full Instructions

View the [Usage Guide](./docs/Usage-Guide.md) for more detailed instructions.

## Contributing

To see the guidelines for Contributing to Kentico open source software, please see [Kentico's `CONTRIBUTING.md`](https://github.com/Kentico/.github/blob/main/CONTRIBUTING.md) for more information and follow the [Kentico's `CODE_OF_CONDUCT`](https://github.com/Kentico/.github/blob/main/CODE_OF_CONDUCT.md).

Instructions and technical details for contributing to **this** project can be found in [Contributing Setup](./docs/Contributing-Setup.md).

## License

Distributed under the MIT License. See [`LICENSE.md`](./LICENSE.md) for more information.

## Support

[![Kentico Labs](https://img.shields.io/badge/Kentico_Labs-grey?labelColor=orange&logo=data:image/svg+xml;base64,PHN2ZyBjbGFzcz0ic3ZnLWljb24iIHN0eWxlPSJ3aWR0aDogMWVtOyBoZWlnaHQ6IDFlbTt2ZXJ0aWNhbC1hbGlnbjogbWlkZGxlO2ZpbGw6IGN1cnJlbnRDb2xvcjtvdmVyZmxvdzogaGlkZGVuOyIgdmlld0JveD0iMCAwIDEwMjQgMTAyNCIgdmVyc2lvbj0iMS4xIiB4bWxucz0iaHR0cDovL3d3dy53My5vcmcvMjAwMC9zdmciPjxwYXRoIGQ9Ik05NTYuMjg4IDgwNC40OEw2NDAgMjc3LjQ0VjY0aDMyYzE3LjYgMCAzMi0xNC40IDMyLTMycy0xNC40LTMyLTMyLTMyaC0zMjBjLTE3LjYgMC0zMiAxNC40LTMyIDMyczE0LjQgMzIgMzIgMzJIMzg0djIxMy40NEw2Ny43MTIgODA0LjQ4Qy00LjczNiA5MjUuMTg0IDUxLjIgMTAyNCAxOTIgMTAyNGg2NDBjMTQwLjggMCAxOTYuNzM2LTk4Ljc1MiAxMjQuMjg4LTIxOS41MnpNMjQxLjAyNCA2NDBMNDQ4IDI5NS4wNFY2NGgxMjh2MjMxLjA0TDc4Mi45NzYgNjQwSDI0MS4wMjR6IiAgLz48L3N2Zz4=)](https://github.com/Kentico/.github/blob/main/SUPPORT.md#labs-limited-support)

This project has **[Kentico Labs limited support](https://github.com/Kentico/.github/blob/main/SUPPORT.md#labs-limited-support)**.

See [`SUPPORT.md`](https://github.com/Kentico/.github/blob/main/SUPPORT.md#full-support) for more information.

For any security issues see [`SECURITY.md`](https://github.com/Kentico/.github/blob/main/SECURITY.md).
