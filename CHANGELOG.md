# Changelog

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

## [3.1.1] - 2026-12-18

### Fixed

- **A page answers its own address only, not every path beneath it.** A page whose route has no placeholder, such as
  `/about`, also answered any longer path with segments it cannot account for: `/about/xyz` and `/about/a/b` rendered
  `/about` with a 200, its canonical pointing back to `/about`. That made an unbounded space of duplicate URLs for
  search engines to crawl, and an old address beneath a page, such as one left over from a removed subpage, could not be
  redirected, since the redirect table is consulted only when nothing matches. Such a path now matches nothing, so a
  redirect rule applies to it and it otherwise gets a 404. The same goes for a literal page sharing its address with a
  deeper template: `/shop/electronics/2026-08/no-such-item` no longer lands on a `/shop/electronics` page. Routes with
  placeholders, contents beneath a slug, and the home page are unchanged. See
  [Resolving a Request](docs/en/pages-and-routing.md#resolving-a-request).

## [3.1.0] - 2026-12-12

### Added

- **A Scriban template knows who is signed in.** The `current_user` variable is the signed-in visitor - `id`,
  `user_name`, `name`, `surname`, `email`, `email_verified` - or empty for everyone else, so a theme's header can show
  the account to a signed-in user and a sign-in link to a visitor, as a Shopify theme does with `customer`. It is
  empty for a user of another tenant than the site's: a tenant's templates see only its own users. See
  [The Signed-In Visitor](docs/en/rendering/scriban-templates.md#the-signed-in-visitor).

### Changed

- `ScribanRenderModelBuilder` has a constructor that also takes `ICurrentUser` and `ICurrentTenant`, the one dependency
  injection uses. The constructor without them is obsolete: a class derived from the builder that still calls it
  builds, but gives every template an empty `current_user` until it passes them on.

## [3.0.1] - 2026-12-07

### Fixed

- **`robots.txt` no longer keeps a site out of Gemini's answers by default.** `Google-Extended` decides both whether
  Google trains its foundation models on a site and whether Google's generative AI products outside Search, such as
  Gemini, ground their answers in it ([Google-Extended](https://developers.google.com/crawling/docs/google-extended)),
  and Google has no token for training alone. It was under `Site.Robots.AllowAiTraining`, off by default, against the
  defaults' own policy of being cited in AI answers; it now follows `Site.Robots.AllowAiSearch`, on by default.
  `GPTBot`, `ClaudeBot` and `CCBot` stay under the training switch. Google Search, AI Overviews included, is not
  affected either way. See [robots.txt and llms.txt](docs/en/seo/robots-and-llms-txt.md).

## [3.0.0] - 2026-12-05

### Added

- **The administration API answers the address of a content being edited.** `IContentAdminAppService.GetPathAsync`
  (`POST api/site-admin/contents/path`) builds it from a page, a language, a slug, a publish time and field values, as
  the site builds a saved content's (`Page.PreviewContentPath`), with the language's prefix; a placeholder with no
  value yet shows as its token. `PageDto.HasSlug` and `IsSlugOptional` tell what a page's route asks of a slug.
- **The theme workbench asks before it is left with a file that is not saved.** Going to another page of the admin UI
  opens a confirmation, `LeaveThemeConfirm` of the `Site` resource; closing the tab or reloading asked already.
- **The content editor asks before it is left with something unsaved.** Leaving with changes to the form, or with files
  the edit uploaded, opens a confirmation that has to be answered, and says that the uploaded files are deleted when there
  are any; the browser asks too when the tab is closed or the page reloaded. Saving, or leaving an untouched editor,
  asks nothing. The texts are `LeaveEditorConfirm` and `LeaveEditorWithUploadsConfirm` of the `Site` resource (English,
  Japanese and Simplified Chinese; the other languages show the English). See
  [Admin UI](docs/en/admin-ui.md).
- **The theme check warns about what search engines and link previews miss on a rendered page.** The trial render reads
  each page it renders for a title, a description, the language of `<html>`, a viewport, an `<h1>`, an `alt` on every
  image, a text on every link and an `og:image`, and the home page for structured data, after Lighthouse's SEO audits
  and the axe-core rules it runs. Each is a warning, once per kind, with the first address, how many pages have it and
  their page templates (`ThemeIssue:TitleMissing`, `DescriptionMissing`, `LanguageMissing`, `ViewportMissing`,
  `HeadingMissing`, `ImageAltMissing`, `LinkTextMissing`, `ShareImageMissing`, `StructuredDataMissing`), so no theme
  that published before stops publishing. See [Trial Render](docs/en/rendering/scriban-templates.md#trial-render).
- **The theme guide says what every site needs**: a title and a description of its own on each page, one `<h1>`, image
  `alt`s and link texts, a home page with text of its own, contact details, opening hours, prices and how to book as
  text with `tel:` links, a page about who runs the site and one to get in touch, and structured data on the home page
  of the schema.org type that fits the site. It is the
  [What Every Site Needs](docs/en/rendering/scriban-templates.md#what-every-site-needs) section of the Scriban page,
  which `site://theme-guide` serves; its example layouts now write the viewport.
- **`site_create_content` and `site_update_content` warn about a content without an SEO description** when its content
  type has the SEO field, as they warned about one that is too long. See [Tools](docs/en/mcp/tools.md).

### Changed

- **The content editor shows the address the site will serve, from the server.** It used to build the address itself,
  with its own copy of the route parsing and of .NET's date, number and Guid formats, which could differ from the
  site's; it asks `GetPathAsync` a moment after each change, and reads what the route asks of a slug from `PageDto`.
- **The page form picks the parent page from the same page tree as the content list's filter**, in place of a searchable
  ng-zorro tree select; the page being edited and the pages beneath it are left out of it, as before.
- **Breaking: `RouteMatchKindDto` and `SiteThemeUsageKindDto` are `RouteMatchKind` and `SiteThemeUsageKind`.** Each was
  a copy of the domain's enum, with the same values; the enums moved to `Dignite.Site.Domain.Shared`
  (`Dignite.Site.Routing`, `Dignite.Site.Themes`) and the contracts use them. The values sent are unchanged; in
  `@dignite/ng.site` the proxy is `SiteThemeUsageKind`.
- **Breaking: leftovers of the module template and guards for cases that cannot happen are gone.**
  - Unused types: `SiteAppService`, `SiteCommonAppService`, `SiteController`, `SiteCommonController`, the empty
    permission groups `SitePermissions`, `SiteCommonPermissions` and `SitePublicPermissions` with their providers and
    texts, and `eSitePolicyNames.FieldGroups*` in `@dignite/ng.site`, which no permission backs.
  - `Dignite.Site.Public.Web` no longer depends on Mapperly, which it never used.
  - `SitePreviewState` takes the `ISiteThemePreviewSource` that both kinds of host register; `IsAvailable` is gone,
    and a preview is `Ticket != null`. `SitePreviewConsts.QueryKey` is `SiteThemePreviewConsts.QueryKey`.
  - A page's `Template` cannot end in `.cshtml` (`PageConsts.TemplatePattern`), so
    `SiteRenderViewModelBuilder.ResolveTemplateName` and the controller's `ResolveTemplateName` are gone.
  - `SiteReleaseFileContent.Body` is never null: a static file read without its body has an empty one.
  - `SeoClock` moved to `Dignite.Site.Domain.Shared`, and `Dignite.Site.Public.Application.Contracts.Seo.ClockExtensions`
    is gone.
  - `SiteHeadMetadataHtml.Build` and `BuildTags` take `SiteHeadOptions` only.
  - The MCP `FileTools` and `SiteThemeTransferTools` take `SiteMcpLinks`, which makes their links absolute, and
    `SiteMcpNameResolver.GetReleaseAsync` finds a release by number for every theme tool.
- **Breaking: deleting a content type that contents still use answers `Site:020003`.** The refusal moved from
  `ContentTypeAdminAppService` into the new `ContentTypeManager.DeleteAsync`, and is a `ContentTypeHasContentsException`
  rather than a `UserFriendlyException` with the `ContentTypeStillHasContents` text, which is gone. `ContentTypeManager`
  takes an `IContentRepository`, and `CreateAsync` also takes the `Page` itself, which creating a page uses for its
  default content type instead of saving the page halfway.
- **Breaking: the entity-to-DTO mappers produce the whole DTO.** `ObjectMapper.Map` now fills
  `ContentDto.FieldValues`, `ContentTypeDto.Fields` and `FieldDto.Configuration`, which every application service
  filled by hand. Gone with that: `Dignite.Site.Common.RouteMatchEntityDtoExtensions` and the protected `MapToDto`
  and `MapContentType` of the page, content type and field application services. A page with its content types is
  `page.ToDtoWithContentTypes(ObjectMapper)`; `PageDto.ContentTypes` stays null otherwise. A theme snapshot is
  `SiteTheme.ToSnapshotDto` or `SiteRelease.ToSnapshotDto`, replacing `SiteThemeAdminAppService.ToWorkingCopySnapshot`.
- **Breaking: `Page.NormalizeRoute` and `PageRoute.SupportedPlaceholders` are gone.** `Page.NormalizeRoute` only called
  `PageRoute.Normalize`, which every caller now uses, and nothing read `SupportedPlaceholders`. The key a route capture
  is stored under in `RouteMatchDto.FilterValues`, `name` or `name:FORMAT`, is read back with the new
  `PageRoute.ParseCaptureKey`.
- **Breaking: Site's files are kept in Dignite Blob Management; Site's own file library is gone.** The images and
  attachments of contents, the share images and the files a theme links are stored in Blob Management, which the host
  installs (Application, HttpApi and Entity Framework Core), with `images`, `attachments` and `theme-assets` declared in
  code with their presets and every file Site keeps marked public. Uploads are checked by Blob
  Management's presets (the `images` preset stores a JPEG as WebP, turned upright, as Site did, and a PNG of 64 KB or more
  as lossless WebP). Blob Management
  authorizes no user, so Site does: `IFileAdminAppService` (`api/site-admin/files`) asks for an upload ticket, confirms
  the uploaded file and deletes it, and lists the containers and files, by the permission of the container - the
  `SiteAdmin.Contents.*`, `SiteAdmin.Seo.Update` and `SiteAdmin.Themes.Edit` that uploading needed before Site's files
  moved. Gone: the file library's entities and repositories (`Dignite.Site.Files.FileDescriptor`, `DirectoryDescriptor`,
  `IFileDescriptorRepository`, `IDirectoryDescriptorRepository`, `FileDescriptorSorting`, `FileDescriptorConsts`,
  `DirectoryDescriptorConsts`, with the Entity Framework Core and MongoDB repositories, and the `FileDescriptors` and
  `DirectoryDescriptors` sets of `ISiteDbContext` and `ISiteMongoDbContext`), the administration API of directories, the
  file library's upload links, `FileDescriptorManager`, `DirectoryManager` and the error codes `Site:0700xx`, `Site:080001` and `Site:080003`. See [Files](docs/en/files.md).
- **Breaking: browsers read Site's files from Blob Management.** A file's address is Blob Management's public address,
  `/blobs/{container}/{blob}` (with `?__tenant=` for a tenant's file), relative, as the file's `url` gives it, and fields,
  settings, CKEditor's HTML and templates store it as it is; Site no longer reads, converts or caches a file's bytes.
  `SiteFileUrl.Sized` writes Blob Management's `?width=&height=` and rounds a size given alone up to one of
  `SiteImageSizes.All`, the sizes the host allows on Site's containers. Pictures are served in their stored format:
  Site's WebP for a browser that takes it, JPEG for one that does not, and PNG as lossless WebP are gone, as are
  `IFilePublicAppService`, `GetFileInput`, `SiteFileFormats`, `SiteImageRenderingOptions`, `SiteImageConsts`,
  `SiteFileTypes`, `SiteFileUrl.Build` and `SiteFileUrl.Normalize`, and Site's references to
  `Dignite.Abp.BlobStoring.Imaging` and SkiaSharp. `/api/site-public/files/{container}/{blob}` and its `download/` address
  answer `301` with Blob Management's address of the file, so the addresses stored before keep working. See
  [Addresses](docs/en/files.md#addresses) and [Serving Files](docs/en/files.md#serving-files).
- **MCP: Site's file tools are rebuilt on Blob Management's upload tickets.** `site_list_file_containers`,
  `site_create_upload_url`, `site_confirm_file`, `site_list_files`, `site_get_file` and `site_delete_file` replace the
  nine file and directory tools; `site_upload_file`, `site_update_file`, `site_list_directories` and
  `site_create_directory` are gone, with `SiteMcpFileOptions` and the raised request size limit. An upload link takes a
  form (`curl -F`) rather than the body of a `PUT`, goes to Blob Management, and the file is kept with
  `site_confirm_file`. The theme and upload links take their address from the new `SiteMcpOptions.BaseUrl`. See
  [MCP](docs/en/files.md#mcp).
- **Breaking (Angular): the admin UI attaches files with its own file input.** The file field (key `FileExplorer`), the
  SEO field's share image and the default share image of the SEO settings render `site-file-input`, which uploads with a
  ticket from Site's API straight to Blob Management and confirms the file. CKEditor uploads take the same way. A file
  uploaded while a form is edited and removed again is deleted once the form is saved (`SiteUploadCleanup`). The file
  field's configuration lists the containers the user may upload to. Removed from `@dignite/ng.site`: the file picker,
  the browsing modal, the directory tree, the upload component, `ValidatorsService` and `ObjectUrlService`; the admin
  directory proxies went with them, and so did the texts of the file library's screens in the `Site` resource
  (`Files:MyFiles`, `Files:Move` and twenty others no screen uses any more). Added: `SiteFileInputComponent`,
  `SiteFileUploadService`, `FileAdminService`, `SiteUploadCleanup`, `fileOfUrl`, and `SiteFileContainersService`, which
  asks once for the containers the user may upload to and shares the answer among the file inputs of a form and the file
  field's configuration. The admin UI posts an upload to, and shows files from, the `BlobManagement` API
  (`environment.apis.BlobManagement`, else `apis.default`); `absoluteFileUrl` and `relativeFileUrl` take both API hosts.
  See [Admin UI](docs/en/admin-ui.md).
- **A file field can pick from the files already uploaded, directories included.** The new setting `FileExplorer.InputMode`
  (`Upload`, the default, or `Library`) makes the field's button open a window over the container's files - searchable,
  paged, several at a time when the field takes several, with an upload into the directory shown - and, when the container
  sets `AllowDirectories` and the user may see them, its directory tree, where directories are created, renamed and deleted
  as far as the user's grants on the container go. `GET api/site-admin/files` and `POST api/site-admin/files/upload-tickets`
  take a `directoryId`. The directory permissions are Blob Management's: grant `BlobManagement.Container.View` (or give
  the role the management permission) and `CreateDirectories`, `UpdateDirectories` and `DeleteDirectories` on each
  container. See [Directories](docs/en/files.md#directories).

- **`file_url` takes its width as optional.** A Scriban template that wants the image as stored writes
  `file_url url` instead of having to name a width, and `null` counts as not given: it used to be turned into
  `Width=0`. `file_url url null 200` scales by height alone. `SiteFileUrl.Sized` (both `Dignite.Site.Files` and
  `Dignite.Site.Public.Templating`) takes `int? width` to match: a call that passes an `int` compiles as before, but
  code built against an earlier version needs a rebuild. See
  [Functions](docs/en/rendering/scriban-templates.md#functions).
- **The Theme screen renders only the pages a save affects.** Opening the screen reads the theme without rendering
  any page, and saving, creating, renaming or deleting a file renders only the pages that file takes part in - as
  their template, their layout or a partial either includes; a stylesheet renders none. What an earlier render found
  about the other pages stays listed, and a note under the findings says how far the last check rendered. **Check**
  and **Publish** still render the whole sample. `GET api/site-admin/theme/check` takes `render` (`All` by default,
  `None`, or `Affected` with `changedPath`) and says which pages it rendered (`render`, `renderedTemplates`); each
  finding says whether the render found it (`foundByRender`) and on which page templates (`templates`).
  `ISiteThemeAdminAppService.CheckAsync` takes an optional `SiteThemeCheckInput`: a call without one compiles and
  behaves as before, but code built against an earlier version needs a rebuild; in `@dignite/ng.site`,
  `SiteThemeAdminService.check` takes a `SiteThemeCheckInput`. See
  [Trial Render](docs/en/rendering/scriban-templates.md#trial-render).
- **Dignite ABP Modules 10.7.8**, the first release with Blob Management on NuGet.org, and `@dignite/ng.blob-management`
  on npmjs. Blob Management's BLOB and file APIs are ABP integration services at `integration-api/blob-management/`,
  hidden unless the host exposes them - which a host that installs Blob Management in its own process, as Site's does,
  has no reason to do; Blob Management run as a service of its own sets `ExposeIntegrationServices` (see
  [Blob Management as a Service of Its Own](docs/en/files.md#blob-management-as-a-service-of-its-own)). Blob Management
  soft-deletes a file and keeps its bytes, for a business system that restores the record referring to it; Site has no
  restore, so deleting a file in Site - the administration API, the MCP tool and the cleanup of an upload no saved form
  holds - deletes it for good, bytes included.
- **A site closed to indexing says `noindex`, and lets Google and Bing in to read it.** With `Site.Robots.AllowIndexing`
  off, every page's head metadata is `noindex` (the robots tag, `robots_content`, and `RobotsContent` of
  `/api/site-public/head-metadata`), and the pages, the sitemap, the feeds and `llms.txt` are sent with
  `X-Robots-Tag: noindex`. `robots.txt` used to disallow every crawler, so no search engine could read a `noindex`, and an
  address other sites link to could still be listed without a description. It now lets `Googlebot` and `Bingbot` fetch
  everything but the theme's static files (`/site-assets/`) and the site's files (`/blobs/`), and still disallows every
  other crawler. An open site's `robots.txt` is unchanged. A front end that serves the site from another process sends
  the header itself. See [A Site Closed to Indexing](docs/en/seo/robots-and-llms-txt.md#a-site-closed-to-indexing).
- **Breaking: every site serves `llms.txt`, and `Site.EnableLlmsTxt` is gone.** It was off by default, so `/llms.txt`
  answered `404` unless a site turned it on. It costs almost nothing and lists only pages the sitemap already lists, and a
  site closed to indexing sends it with `X-Robots-Tag: noindex`, so there is nothing to turn off. `SiteSettings.EnableLlmsTxt`
  and its texts are removed, and `IRobotsDocumentAppService.GetLlmsTxtAsync` never returns `null`. See
  [robots.txt and llms.txt](docs/en/seo/robots-and-llms-txt.md).

### Fixed

- **Without `Site.PrimaryDomain`, absolute URLs follow the request in any application with `Dignite.Site.Public.Web`.**
  The fallback to the request's scheme and host that [Primary Domain](docs/en/settings.md#primary-domain) describes was
  only in the repository's own development host, so another host failed with `Site:050001` until every site had a primary
  domain. `Dignite.Site.Public.Web` now supplies it through `ISiteRequestBaseUrlAccessor`, which
  `SettingSiteBaseUrlResolver` reads when the setting is empty or malformed.
- **The page API and the feeds pick the page that an address renders.** When several pages share an address, finding a
  page by its address (`IPageRepository.FindByPathAsync`, `FindHomePageAsync`) preferred a different one from route
  resolution, which also prefers a template without a slug, and could return an inactive page that hid an active one.
  Both now look at active pages only and order them by `PageRoute.AddressPrecedence`, as route resolution does.
- **`IContentPublicAppService.GetBySlugAsync` matches the culture however it is spelled**, as the administration lookup
  does: `IContentRepository.FindBySlugAsync` normalizes it.
- **The SEO field's limits are described as advised widths in columns** to MCP clients, as
  [Field Types](docs/en/field-types.md) documents them, rather than as character maxima.
- **Images uploaded into a CKEditor field, and files uploaded in an edit that is never saved, are no longer left behind.**
  The content editor deleted an upload that the saved form no longer holds only for the file inputs, and only after a
  save: an image inserted into a CKEditor field was never tracked, and nothing ran when the editor was left without
  saving, so those files stayed in Blob Management, public and counted against the allocation. A CKEditor image the
  saved text does not hold is now deleted when the content is saved, and what an edit uploaded without ever saving is
  deleted when the editor is left, after the confirmation below. A file stays when the browser is closed or the page
  reloaded in the middle of an edit. See [Attaching Files in the Admin UI](docs/en/files.md#attaching-files-in-the-admin-ui).

### Migrate

- **Install Blob Management in the host** and declare its containers, with the same names and the same storage provider
  and settings as Site's containers had, so the stored bytes are where Blob Management looks for them; add a migration
  for `BlobFileDescriptors` and `BlobDirectoryDescriptors`. See
  [Installing Blob Management in the Host](docs/en/files.md#installing-blob-management-in-the-host).
- **Move the files of Site's old file library with `Dignite.Site.BlobManagement.Migration`**, before the tables
  `SiteFileDescriptors` and `SiteDirectoryDescriptors` are dropped: an address only the old library knew is not found
  afterwards. Depend on `SiteBlobManagementMigrationModule` and keep the two tables in the host's model
  (`ConfigureSiteLegacyFileLibrary()`, and `ISiteLegacyFileLibraryDbContext` on a `DbContext` that replaces
  `ISiteDbContext`) in the migration that adds Blob Management's tables; seed the data, in a dry run first; then remove
  them, and the next migration drops the two tables. See
  [Migrating the Files of an Earlier Version](docs/en/files.md#migrating-the-files-of-an-earlier-version).
- **Permissions stay Site's.** Uploading to `images` and `attachments` needs `SiteAdmin.Contents.Create` or `.Update`
  (`images` also `SiteAdmin.Seo.Update`), and to `theme-assets` `SiteAdmin.Themes.Edit`; the roles that edit contents and
  the theme hold them already. Nothing of Blob Management's own is granted: in the same process Site is a trusted caller.
- **Run ASP.NET Core's rate limiter** after routing (`app.UseRateLimiter()` after `app.UseRouting()`) in the host that
  installs Blob Management: its anonymous addresses - the public read and its resizing, the upload with a ticket - name
  rate limiting policies, which act only there.
- **Allow Site's sizes on its containers**: `UseBlobManagementPublicSizes(SiteImageSizes.All.ToArray())` on `images`,
  `attachments` and `theme-assets`, in the host that runs Blob Management. Blob Management answers any other size with
  `400`, `og:image`'s 1200 x 630 among them. A template that asks `file_url` for a width and a height together gives a
  pair from that list. See [Serving Files](docs/en/files.md#serving-files).
- **`/blobs/` answers on the site's origin.** An application that serves the site and installs Blob Management and
  Site's HttpApi does so already. Otherwise - a site served by an application of its own, apart from the administration
  API, or Blob Management run as a service of its own - the gateway routes `GET` and `HEAD` on `blobs/` from every site's
  origin to the application that runs Blob Management, and `api/site-public/files/` to the one that runs Site's HttpApi,
  for the earlier addresses; the gateway in front of the admin UI's `BlobManagement` API routes `blobs/` and
  `api/blob-management/` there too, for previews, uploads and the file picker's directories. A host that runs several instances persists and shares the Data Protection key ring. A CDN in front
  of `blobs/` caches resized pictures, which Blob Management renders on every request that reaches it. See
  [Reaching Blob Management from Every Site](docs/en/files.md#reaching-blob-management-from-every-site).
- **Blob Management may run as a service of its own**: the host swaps its three modules for
  `BlobManagementHttpApiClientModule` and configures Site as an OAuth client that Blob Management grants
  `BlobManagement.Container.Files` on the three containers. The Angular admin UI points `apis.BlobManagement` at it and
  asks for its scope in `oAuthConfig.scope`. Site reads the containers' limits as that client. See
  [Blob Management as a Service of Its Own](docs/en/files.md#blob-management-as-a-service-of-its-own).
- **A host that configured `SiteImageRenderingOptions`** removes it: Site renders no pictures.
- **A host or tenant that set `Site.EnableLlmsTxt`** removes the value: Site no longer reads it, and a stored value is
  ignored.
- **A host that configured `SiteMcpFileOptions`** sets `SiteMcpOptions.BaseUrl` for the theme links instead of
  `UploadBaseUrl`.

## [2.3.0] - 2026-11-09

### Added

- **Images are served as WebP to a browser that takes it.** `/api/site-public/files/` serves a stored WebP as it is
  and a PNG as lossless WebP, so a screenshot, a logo or a picture with text keeps every pixel and its transparency,
  to a request whose `Accept` lists `image/webp`, with `Vary: Accept`; a request that does not, such as a social
  network fetching an `og:image`, gets a JPEG made from a stored WebP (PNG when it has transparency) and anything else
  as stored. At its stored size a PNG stays as stored when its WebP would be no smaller; a GIF is never converted, and
  the download address always serves the stored file. `?Format=webp`, `?Format=jpeg` or `?Format=original` fixes the
  format (`GetFileInput.Format`, values in `SiteFileFormats`). A process keeps rendered images in memory, renders an
  image once however many requests ask for it at the same time, and runs at most half its processor count of
  renderings at once; `SiteImageRenderingOptions` sets these and the encoding qualities. See
  [Serving Files](docs/en/files.md#serving-files).

### Changed

- **A JPEG uploaded to `images` is stored as WebP.** It is re-encoded once as lossy WebP at quality 85, turned upright
  by its EXIF orientation and shrunk in the same step, so what is stored, and what a browser downloads, is small: a
  1984 x 935 banner exported from Photoshop, 18 MB of which 0.9 MB was the image and the rest Extended XMP, is stored
  as about 90 KB. The file is named `.webp`, its recorded type is `image/webp` and its listed name takes the `.webp`
  extension. A PNG keeps every pixel, less the metadata a design tool writes into its text chunks; a GIF and a WebP
  are kept as they are. A picture wider than 2560 or taller than 4096 pixels is shrunk (was 1920 x 1920); a tall
  graphic is not shrunk for its height below 4096, the largest picture the read side renders. The limit of `images`
  is 25 MB (was 10 MB), on the file as sent. A file's recorded type and size are those of what is stored. Images
  stored by an earlier version stay as they were stored. See [Containers](docs/en/files.md#containers).
- **`FilePublicAppService` takes `ImageVariantRenderer` and `RenderedImageCache`** instead of `IImageResizer`, and its
  decode-timeout members are gone: a subclass changes its constructor.
- `FileContainerConfigurationDto.CompressesImages` (and `compressesImages` of `site_list_file_containers`) is `true`
  for `images` again: a JPEG is re-encoded as WebP.
- Depends on Dignite ABP Modules 10.7.5, whose `ImageMetadataStripContributor` and public `ImageHeaderReader` the
  above uses.
- **The unsaved dot on a tab of the Theme screen is half the size**, and sits in the middle of the file name's line.

### Fixed

- **A resized photo is upright.** A camera stores a portrait photo sideways and records the turn in its EXIF
  orientation; the `?Width=` resize decoded the pixels without it and dropped the EXIF, so a resized portrait came out
  on its side. Every rendered image is now turned by its orientation before it is encoded.
- **A photo the `images` container shrinks is stored upright.** ABP's SkiaSharp resizer decodes a picture without its
  EXIF orientation and re-encodes it without the EXIF, so a portrait photo larger than the box - a 48-megapixel phone
  photo, 8064 x 6048 - was stored on its side. Site now registers `UprightSkiaSharpImageResizerContributor` in place of
  ABP's `SkiaSharpImageResizerContributor`: it turns the picture by its orientation, then resizes and encodes it as
  ABP's does, with the same resize modes, so the box is filled by the photo as it is seen. A photo stored sideways by
  an earlier version stays as it was stored; upload it again to store it upright. See
  [Containers](docs/en/files.md#containers).
- **Opening a theme file written with `\r\n` line breaks no longer marks it unsaved.** CodeMirror reads every line break
  as `\n`, and the Theme screen's code editor compared the file's text with that document: on the editor's next update
  they differed, so it replaced the whole document and emitted it as an edit. The tab showed the unsaved dot and **Save**
  was on before anything was typed, and saving would have rewritten every line break of the file. A theme taken out of
  a Windows checkout and imported is written this way. The editor now compares the value it is given with the text it
  last took or emitted, puts a reloaded file in without taking it for an edit, and writes an edit back with the file's
  own line break - `\r\n` when every line break of the file is one, `\n` otherwise - so that editing a line changes that
  line. Stored files are not touched: their text, content hashes and the check's fingerprint stay as they are.
- **The Theme screen's code editor says what went wrong instead of staying blank.** CodeMirror and Lezer work only with
  one copy of each of their packages, and an application whose lockfile already had older entries for them - Yarn 1
  keeps those entries - installed a second copy next to the new one. Opening a file then threw from inside CodeMirror:
  with two copies of `@codemirror/state` the editor was never created and only the file's path showed, and with two of
  `@lezer/common` the console reported a `TypeError` once the file was parsed. The editor now catches an exception
  while opening a file, parses the whole file then rather than in CodeMirror's idle callbacks, and receives the
  exceptions CodeMirror catches itself; it shows the message where the file would be, with a hint at duplicate
  packages. When opening a file failed, the editor is hidden and edits nothing until a file is opened again, so an edit
  cannot land in the wrong file. `@dignite/ng.site` now declares `@codemirror/language` (`^6.0.0`), which it imports
  for the parse and which the language packages already brought. How to find and merge the copies:
  [When the Code Editor Shows an Error](docs/en/admin-ui.md#when-the-code-editor-shows-an-error).

## [2.2.0] - 2026-11-06

### Added

- **A page has a share image when its author chose none.** The new setting `Site.Seo.DefaultShareImage` - an image of the
  file library or an absolute URL - is the `og:image` of every page whose SEO field has none, and a template can give one of
  its own in between, such as a post's cover: `site_head { image: content.fields.cover }`, or `image` on
  `<site-head-metadata>`. The author's image wins over the template's, and the template's over the default. An image of the
  file library is cropped to 1200 x 630, as before, and now written with `og:image:width` and `og:image:height`. The setting
  is set on a new **SEO** tab of Setting Management (`provideSiteSettingTabs()` adds it with the Languages tab), with
  `GET`/`PUT api/site-admin/seo-settings`, or with the new MCP tool `site_set_default_share_image`, under two new
  permissions, `SiteAdmin.Seo` and `SiteAdmin.Seo.Update`. `HeadMetadataDto` tells the default from the author's image with
  `IsDefaultOgImage`. See [Share Images](docs/en/seo/index.md#share-images).
- **The head carries the site's name and its languages.** `site_head` and `<site-head-metadata>` write `og:site_name`, from
  `Site.Branding.AppName` when it is set, and `og:locale` and `og:locale:alternate`, the page's language and its
  translations' as Open Graph writes them (`ja_JP`, `zh_CN`, `zh_TW`, `en_US`), and `HeadMetadataDto` has them as `SiteName`, `Locale`
  and `LocaleAlternates`. **A host that wrote these tags itself removes its own, or they are written twice.**
- **A template can say a page is an article.** `site_head { type: "article" }`, or `og-type="article"` with
  `published-time` and `modified-time` on `<site-head-metadata>`, writes `og:type` `article` with
  `article:published_time` and `article:modified_time`. `og:type` was always `website`.
- **Structured data is written for the template, correctly.** The template decides which schema.org types a page carries,
  as before (design doc 5.4, GitHub issue #40), and now gives them to `site_head { schema: ... }` or `schema` on
  `<site-head-metadata>`: Site writes them in one `<script type="application/ld+json">`, several nodes in one `@graph`,
  without empty properties, with `~/` and file library addresses made absolute on the primary domain, and with `<`, `>` and
  `&` escaped so that no text can end the script. A node without `@type` fails the render, which the theme check's trial
  render finds before a publish. See [Structured Data](docs/en/rendering/scriban-templates.md#structured-data).
- **Every request has its breadcrumb.** The home page, the page's ancestors by their parent page, the page and the
  content - with no step for a page that needs a slug at an address a step before it has (a post page under its blog, a
  page of documents at the root), whose content follows that step directly - each named by its title in the language viewed, with a site-relative `path`, an absolute `url`, and its page's
  name and the content's slug, for a template that labels the steps with texts of its own: `breadcrumb` in
  a Scriban template, `Model.Breadcrumb` in a Razor one, `HeadMetadataDto.Breadcrumb` for an external front end - for a
  visible breadcrumb and a `BreadcrumbList` alike. See [Breadcrumbs](docs/en/seo/index.md#breadcrumbs).
- **A theme can be taken out as one zip and brought back in.** `GET api/site-admin/theme/export` downloads the working
  copy, or a release, with each file at its path and the default layout in `.site-theme.json`; `POST
  api/site-admin/theme/import` brings a zip into the working copy, merged (the zip's files added or replacing theirs) or
  replacing it, and lists what changed and the syntax errors of the templates brought in. Nothing goes live. A zip with
  anything wrong is refused whole, every problem listed in the language of the request (`Site:090014`). An AI client asks for a one-time link instead -
  the new MCP tools `site_create_theme_download_url` and `site_create_theme_upload_url`, and `POST
  api/site-admin/theme/export-links` and `import-links` - so that the bytes go between the site and the disk and never
  through the model; a used or expired link is refused with `Site:090015`. The Theme screen has **Export** and **Import**
  buttons, and an **Export** for each release. See [Exporting and Importing](docs/en/rendering/scriban-templates.md#exporting-and-importing).
- **The MCP tools that store a content say when its SEO title or description is too wide.** `site_create_content` and
  `site_update_content` return `warnings` when a value is wider than the SEO field's limit; the content is stored all the
  same.
- **A Scriban template does what a Razor view did**, found by turning a whole Razor site into a theme:
  - `contents` and `content_counts` take `field_filters` (`{ category: "news", featured: true }`), `published_after` and
    `published_before`, so a block lists the featured cases or this month's posts, and an archive page lists the posts of
    its child page with the route's own filters passed on. On the current page they add to the route's filters.
  - `adjacent_contents` gives the older and the newer content beside `content` (`{ previous, next }`), as
    `IContentPublicAppService.GetAdjacentAsync` gives a Razor view, however many contents the page has.
  - `t` fills a text's placeholders, as `L["key", arguments]` does: `t "Pager:Page" null page_no total`, numbers and
    dates formatted in the page's language.
  - `query` holds the request's query string, by lower-case name: `query.service` on `/start?service=design`.
  - `languages` items have `native_name`, the language's name in itself (`日本語`, `Français`), and so does
    `SiteLanguageSwitchItem.NativeName` for a Razor view.
  - `app_file_url "/libs/abp/core/abp.js"` addresses a file of the application's web root with a version from its
    content, as `asp-append-version` does.
  - `text_width` measures a text in a search result's columns, as the SEO field's limits do.

  The Layouts section of [Scriban Templates](docs/en/rendering/scriban-templates.md#layouts) also says how a layout reads
  a variable only some of its pages assign (`this.title ?? page.display_name`), and the function table that
  `render_field name true` writes the value without its label.

### Changed

- **The SEO field's limits are widths, not lengths.** `Seo.MetaTitleCharLimit` and `Seo.MetaDescriptionCharLimit` count
  columns, where a Chinese, Japanese or Korean character takes two, as a search result does: 30 kanji fill a 60-column
  title. The keys and their defaults are unchanged; the admin UI's counters count columns. See
  [Title and Description Length](docs/en/seo/index.md#title-and-description-length).
- **A theme's paths are a file tree: one path is not a file and a folder at once.** A template has no extension, so a
  template `Products/Campus` beside a file `Products/Campus/Pricing` made one path both, and an exported theme could not
  be unpacked onto a disk. Saving or renaming a file to such a path is refused with `Site:090016`, an import that would
  leave one is refused whole (`ThemePackage:PathIsFolder` in `Site:090014`), and the check reports a working copy that
  still holds one (`ThemeIssue:PathIsFolder`, an error). See [The Theme](docs/en/rendering/scriban-templates.md#the-theme).
- **The trial render covers a large site, and says why it stopped.** It renders up to 100 addresses (60 before), adds the
  second page of each list with more than one content (`?page=2`), and renders each template version once as a list, once
  as a detail of each content type and once as a later page before it renders any a second time, so the addresses a large
  site leaves out repeat branches that were rendered; the order of the routes used to leave the last pages out
  altogether. A run that does not render the whole sample says which bound it met: `ThemeIssue:TrialRenderIncomplete` now
  means only that the sample is larger than 100 addresses, `ThemeIssue:TrialRenderOutOfTime` that the 30 seconds ran out,
  and `ThemeIssue:TrialRenderStopped` that an address failed for a reason that is not the theme's, naming it. See
  [Trial Render](docs/en/rendering/scriban-templates.md#trial-render).
- **A preview that cannot be rendered is not answered `403`.** The admin API answered every preview error with ABP's
  status for a business error, which reads as a missing permission. It answers `Site:090006` (no page at the path) with
  `404`; `Site:090005`, `Site:090008` and `Site:090009` (the theme does not render the page) with `422`; and
  `Site:090007` (nothing to render with) with `501`. The other theme errors keep `403`: the theme screen reads a `409`
  as another save of the same file.

### Fixed

- **The host has one theme, like a tenant, on SQL Server.** The unique index that keeps a tenant to one theme
  (`IX_SiteThemes_TenantId`) did not cover the host: EF Core's SQL Server provider gives a unique index over a nullable
  column a `[TenantId] IS NOT NULL` filter, which the host's NULL never passes. Two requests at the same moment, before
  the host had a theme, each made one with its own pair of starting files; the administration API and the site read the
  older one, and the other was left over. `IX_SiteThemeBlobs_TenantId_ContentHash` had the same filter, so a host body
  could be stored twice. Both indexes now have no filter, and SQL Server counts the host's NULL as one value. The second
  of two such requests no longer fails on the index either: `SiteThemeManager` creates the theme in a unit of work of
  its own (`CreateAsync`) and, when the index refuses it, reads the theme the other request made. The theme is read in
  creation time and then id order, so that two rows made in the same instant still read as the same one. SQLite,
  PostgreSQL and MySQL treat NULLs as distinct in a unique index, so there the index still does not cover the host.

  **Applications using the EF Core provider on SQL Server need a migration**: `dotnet ef migrations add` in the project
  that holds Site's tables drops and recreates the two indexes without a `filter`. The theme index cannot be created
  while the host has two themes, so run this script first, or put it at the start of that migration's `Up` with
  `migrationBuilder.Sql(...)`. It keeps the host theme that has work in it (a release, a changed default layout, a file
  edited or added), or, when neither has, the older one, which is the one the administration API showed; deletes the
  other with its files; and keeps one row of each host body stored twice. When both host themes have work in them, it
  deletes nothing and stops with an error that lists them. The Host project's SQLite database needs no migration.

```sql
SET QUOTED_IDENTIFIER ON; -- sqlcmd starts with it off, and a delete from a table with a filtered index needs it
SET XACT_ABORT ON;
SET NOCOUNT ON;
BEGIN TRANSACTION;

-- Every host theme, and whether anyone worked in it: a release, a layout setting changed, or a file edited or added
-- after the theme was made (the skeleton's two files are made with it).
DECLARE @HostThemes TABLE (Id uniqueidentifier PRIMARY KEY, CreationTime datetime2 NOT NULL, Used bit NOT NULL);
INSERT INTO @HostThemes (Id, CreationTime, Used)
SELECT t.Id, t.CreationTime,
       CASE WHEN t.LiveReleaseId IS NOT NULL
              OR t.LastModificationTime IS NOT NULL
              OR EXISTS (SELECT 1 FROM [SiteReleases] r WHERE r.ThemeId = t.Id)
              OR EXISTS (SELECT 1 FROM [SiteThemeFiles] f
                         WHERE f.ThemeId = t.Id
                           AND (f.LastModificationTime IS NOT NULL
                                OR f.Path NOT IN (N'layouts/default', N'css/site.css')
                                OR f.CreationTime > DATEADD(MINUTE, 1, t.CreationTime)))
            THEN 1 ELSE 0 END
FROM [SiteThemes] t
WHERE t.TenantId IS NULL;

IF (SELECT COUNT(*) FROM @HostThemes WHERE Used = 1) > 1
BEGIN
    SELECT * FROM @HostThemes;
    THROW 50000, N'More than one host theme has work in it. Nothing was deleted: keep one by hand.', 1;
END;

-- The one used, or else the one the administration API reads (the oldest).
DECLARE @Keep uniqueidentifier = (SELECT TOP 1 Id FROM @HostThemes ORDER BY Used DESC, CreationTime, Id);

SELECT Id, Used, CASE WHEN Id = @Keep THEN N'kept' ELSE N'deleted' END AS Outcome FROM @HostThemes;

DELETE FROM [SiteThemeFiles] WHERE ThemeId IN (SELECT Id FROM @HostThemes WHERE Id <> @Keep);
DELETE FROM [SiteThemes] WHERE Id IN (SELECT Id FROM @HostThemes WHERE Id <> @Keep);

-- A host body stored twice: the copies are the same text (the hash is of the body), so one stays.
WITH Copies AS (
    SELECT ROW_NUMBER() OVER (PARTITION BY ContentHash ORDER BY CreationTime, Id) AS Number
    FROM [SiteThemeBlobs]
    WHERE TenantId IS NULL)
DELETE FROM Copies WHERE Number > 1;

COMMIT;
```

- **The admin's delete messages show their text.** Deleting a page, content type, content, field or theme file said
  `SuccessfullyDeleted`, a key ABP does not have; they now use ABP's `AbpUi::DeletedSuccessfully`.
- **A rich-text field keeps its `mailto:` and `tel:` links.** The rich-text view's sanitizer allowed `http` and `https`
  links only, so an email or phone link in a content lost its address on the site. Dignite.Abp.FlexFields 10.7.3 allows
  both.

### Migrate

- **A working copy whose path is a file and a folder at once** no longer publishes: the check reports
  `ThemeIssue:PathIsFolder` at the file. Rename one of the two - `Products/Campus` to `Products/Campus/Index`, say, with
  the pages whose `Template` named it - before the next publish. A live release keeps working as it is.
- **Existing roles do not have the new permissions** `SiteAdmin.Seo` and `SiteAdmin.Seo.Update`. Run the host's
  `--migrate-database` (or its migrator), whose seed grants every permission to the `admin` role of the host and of each
  tenant; another role is granted them in the permission dialog.
- **On SQL Server, the two theme indexes change** (see Fixed): add a migration in the project that holds Site's tables,
  and run the cleanup script first when the host may have two themes. The other database providers need nothing.
- **A host behind a gateway** routes `api/site-admin/theme/download/*` and `api/site-admin/theme/upload/*` to Site, as it
  does `api/site-admin/files/upload/*`; the links start with `SiteMcpFileOptions.UploadBaseUrl` when it is set.
- **A derived class**: `SiteHeadMetadataHtml.BuildTags` and `Build` have an overload taking `SiteHeadOptions`, which the
  tag helper and `site_head` now call; `ContentTools` takes an optional `IFieldAdminAppService`. `ContentListQuery` has
  `FindAdjacentAsync`, with `GetContentTypesAsync` and `ToListItem` taken out of `QueryAsync` and `PrepareAsync`;
  `SiteThemeTrialRenderer` has `ToIncompleteIssue`, `GetTemplatePath` and `GetTemplateVersion`, and
  `GetSamplePathsAsync` returns the sample in its new order.
- **A client that read the trial render's warnings**: `ThemeIssue:TrialRenderIncomplete` no longer stands for a run
  stopped by a failure or by the time; look for `ThemeIssue:TrialRenderStopped` and `ThemeIssue:TrialRenderOutOfTime`
  too. **A client of the preview API** that took its `403` for an error of the preview gets `404`, `422` or `501` (see
  Changed).
- **Dignite.Abp.FlexFields 10.7.3**: `DigniteAbpModulesVersion` in a host that pins it is raised to 10.7.3 with Site.
- **The Admin C# client proxies were generated again**, with `SiteSeoSettingsAdminClientProxy` and
  `SiteThemeTransferAdminClientProxy`; `site-admin-generate-proxy.json` now also describes the languages and the file upload
  link endpoints, which it had missed since 2.0.0.

## [2.1.0] - 2026-11-05

### Added

- **Themes can be previewed when the administration API and the site are two applications.** 2.0.0 previewed, issued
  preview links and trial-rendered only with `Dignite.Site.Public.Web` in the administration API's application, so a
  deployment that serves the site from another application (one that calls the Public API through
  `Dignite.Site.Public.HttpApi.Client`) could not use Scriban themes safely: a preview failed with `Site:090007`, the
  trial render skipped every page, and a preview link showed the live site. The two applications now call each other:
  the administration API has the site render the page (`POST /site-preview/render`, enabled by
  `RemoteServices:SitePublicWeb`), and the site reads the previewed theme through a new integration service,
  `ISiteThemePreviewIntegrationService` (`RemoteServices:SitePublicIntegration`, served when the application sets
  `ExposeIntegrationServices`). Each call carries a token of its own, valid for a minute, signed with the Data Protection
  keys the two applications share. See [When the Site Runs in Another Application](docs/en/rendering/scriban-templates.md#when-the-site-runs-in-another-application).

### Changed

- **A preview link goes to the tenant's `Site.PrimaryDomain`.** It went to the address the administration API was called
  at, which is the site's own only in one application. It now uses the address that canonical links and the sitemap use,
  which also works when every tenant has a domain of its own, and fails with `Site:050001` when it is not set. The link
  issuer moved from `Dignite.Site.Public.Web` to `Dignite.Site.Admin.Application`, and `SitePreviewTicket`,
  `SitePreviewTokenProtector` and `SitePreviewOptions` moved from `Dignite.Site.Public.Web` (`Dignite.Site.Public.Preview`)
  to `Dignite.Site.Common.Application.Contracts` (`Dignite.Site.Themes`). A host that replaces one of them changes its
  `using`. `SitePreviewConsts.ProtectorPurpose` is now `SitePreviewTokenProtector.Purpose`.

### Fixed

- **The check says when it could not render the pages.** An application with no renderer skipped every page of the
  [trial render](docs/en/rendering/scriban-templates.md#trial-render) without a word: the check read as a theme whose pages
  rendered well, and a publish went ahead unchecked. It now reports a warning, `ThemeIssue:TrialRenderUnavailable`, with
  the number of sample pages left unrendered, whenever the theme renders a page. A publish still goes ahead, as before.

## [2.0.0] - 2026-11-04

### Added

- **`site_preview` can read a page of any size.** Its HTML was cut at 32 KiB from the start, so the end of a long page - a
  footer, the last items of a list - could not be read at all, and a home page of 32,548 characters was 220 short of it. It
  takes an `offset`, and the result carries `offset` and `nextOffset`: a client repeats the call with `nextOffset` until it
  is null and the parts put together are the page. A part never ends inside a character outside the Basic Multilingual Plane
  (an emoji), so the parts rejoin exactly. A part is still at most 32 KiB, or `maxHtmlLength`; `isTruncated` now means that
  the page goes on after the part.

- **The check warns about a link to an id the page does not have.** A `<use href="#icon-github">` whose symbol is not in
  the page shows nothing and fails nothing, so a theme kept a blank icon unnoticed. The trial render now reads the pages it
  rendered for `href="#id"` and `url(#id)` that nothing on the page defines (found in the rendered page, not in a template:
  a layout or another partial may define the id) and reports each id once, with the first address that has it, as a warning
  (`ThemeIssue:FragmentReferenceNotFound`) that does not stop a publish. Another file (`href="sprite.svg#icon"`), an empty
  `#` and `#top` are not reported.
- **An AI client can look at the site in a browser before it publishes.** `site_preview` returns a page's HTML, which shows
  its markup and head tags but not how it looks: a broken layout, a missing image or a font that did not load cannot be
  seen in it. `site_get_preview_link` returns the signed [browser preview](docs/en/rendering/scriban-templates.md#in-a-browser)
  link the Theme screen already issued (`GET /preview-link`) for a path and, optionally, a release number: a client with a
  browser opens it, takes a screenshot and follows the site's links with the working copy in place of the live release,
  visitors seeing no change, and `site_preview` stays for reading the markup and the head. The link shows unpublished work
  to whoever holds it, so the tool says to keep it to the user and the client's own browser.

- **An AI client can read how to write a theme.** The variables a template sees and the functions it can call were
  written only in the documentation, which a client connected over MCP does not have, so a model wrote templates from
  what it remembers of Liquid. The `site://theme-guide` resource and the `site_get_theme_guide` tool return the page
  [Scriban Templates](docs/en/rendering/scriban-templates.md) itself, embedded in `Dignite.Site.Mcp`, and the MCP
  instructions tell the model to read it before it writes a template. The descriptions of `site_create_page` and
  `site_update_page` named `site_save_template`, a tool that no longer exists; they name `site_save_theme_file`.
- **A Scriban theme carries its own texts.** `t` used to read the files a host ships next to its Razor views, so a
  tenant could not write the texts of a theme without a deployment, and a rollback or a preview left them behind.
  A theme's `locales/{culture}.json` files, in ABP's localization format, are now published, previewed and rolled
  back with the theme, and `t` reads them and nothing else, in the page's language, its parent languages and the
  site's default language. Razor views keep reading the host's files, as before. `locales/` is the one folder a
  theme gives a meaning to; the check before a publish reports a file in it that is not valid, that says another
  language than its name does, or that repeats a language, as errors (`ThemeIssue:TextFileInvalid`,
  `ThemeIssue:TextFileDuplicate`), and never as unused. The files are static files too, so they are served at
  `/site-assets/locales/{culture}.json`. See
  [Texts in a Scriban Theme](docs/en/rendering/template-localization.md#texts-in-a-scriban-theme).
- **A Scriban template can have a version for one language.** `Default.ja` is the Japanese version of `Default`,
  `blog/post.zh-Hant` the Traditional Chinese version of `blog/post`: when a language needs a structure of its own, the
  page is rendered by the version for its language, else for its parent languages (`zh-Hant-TW` tries
  `.zh-Hant-TW`, `.zh-Hant`, `.zh`), else by the template itself. The page template, its layout and every template it
  includes are looked up this way, each for its own version, and a version has its own front matter. A theme with no
  versions looks every template up once, as before. The extension must be a language the runtime knows, spelled the
  way it spells it, and is the one extension besides a static file's that a theme file may have: `post.tpl` is still
  refused. The check before a publish holds the versions to what their template is used as, and reports a version
  without its template as an error (`ThemeIssue:LanguageVersionWithoutTemplate`); renaming a template renames its
  versions; a preview reports the template it rendered. See
  [Templates for One Language](docs/en/rendering/scriban-templates.md#templates-for-one-language). **`CreateTemplateLoader`
  of `ScribanPageRenderer` takes the page's languages, `SiteTemplateLoader` takes them as an optional third argument,
  and `ScribanPageRender` has a `TemplatePath`: a derived class must adjust.**
  **`ScribanPageRenderer` no longer takes `IStringLocalizer<SiteTemplateResource>`, `TextFunction` takes the
  theme's `SiteThemeTextCatalog`, the page's language and the site's default language, and `ScribanRenderScope`
  takes the default language: a derived class must adjust its constructor.**

- **Published contents can be counted by the value of a field.** `GET api/site-public/contents/count-by-field` and
  `IContentPublicAppService.GetCountByFieldAsync` return how many contents carry each value of a field - the news per
  category - among the contents selected by the same filters as the content list (page, language, content type, text
  filter, publish window, field conditions), grouped in SQL over the field index. A content with several values of the
  field is counted under each; a field of a type that cannot be indexed gives no groups. Scriban templates call it as
  `content_counts { field: "category" }`, which on the current page also applies the route's filters except the one
  on the grouped field. See [Scriban Templates](docs/en/rendering/scriban-templates.md#counting-contents-by-a-field).
  **A class implementing `IContentRepository` or `IContentPublicAppService` must add `GetCountByFieldValueAsync` /
  `GetCountByFieldAsync`, and `ContentPublicAppService` now takes `IFieldRepository` and `IFieldTypeResolver`.**
- **A Scriban template can turn the pages of a list from the address.** The request's `?page=2` is the template's
  `page_no` - 1 without it, or with anything that is not a page number - which it passes on with
  `contents { page_no: page_no }`; `page_url 3` writes the address of another page of the same list, for a pager;
  and beyond page 1 `site_head` writes the canonical URL and the alternates with the page number, as
  `<site-head-metadata current-page>` does, without the template passing anything. The query parameter's name is
  `SiteScribanOptions.PageQueryKey`, `page` by default. The same number is `SiteRenderViewModel.CurrentPage` for a
  Razor view, and a preview over the API or MCP takes it on the path (`/ja/blog?page=2`). See
  [Paging](docs/en/rendering/scriban-templates.md#paging). **`SiteThemePreviewRenderer` now takes
  `IOptions<SiteScribanOptions>`, `SiteHeadFunction` the page query key, and `SiteRenderController`'s
  `BuildPageViewModel` / `BuildContentViewModelAsync` the page number: a derived class must add the parameter.**
- **The languages of a site can be set from the application.** `GET` and `PUT api/site-admin/languages`, the
  `site_set_languages` MCP tool and a Languages tab on the admin UI's Setting Management page read and set the whole ordered
  list - the first language is the default, whose pages have no URL prefix - for the current tenant, or, on the host's
  own site, as the default of every site that sets none. A tag that is not a language is refused, not repaired. Two new
  permissions, `SiteAdmin.Languages` and `SiteAdmin.Languages.Update`. The tab is `provideSiteSettingTabs()` of the new
  `@dignite/ng.site/setting-management` entry point, next to `provideSettingManagementConfig()`; `@abp/ng.setting-management` is an
  optional peer dependency. See [Settings](docs/en/settings.md) and [Admin UI](docs/en/admin-ui.md).
  **`Dignite.Site.Domain` now depends on ABP's Setting Management (`Volo.Abp.SettingManagement.Domain`)**, as ABP's own
  modules do, and writes the setting through its `ISettingManager`. A host needs Setting Management's data store; one that
  already runs it, as the ABP application templates do, needs nothing more.
- **A file can be uploaded through a one-time link.** The bytes of a photo, a background or an icon do not go through an
  AI client: `site_create_upload_url` (and `POST api/site-admin/files/upload-tickets`) returns a link that takes the file
  as the body of a `PUT` (`api/site-admin/files/upload/{ticket}`, anonymous: the link is the credential), with the command
  that sends it for POSIX shells and for PowerShell. The link is signed with ASP.NET Core Data Protection, so the host's key
  ring is shared by its instances; it is good for ten minutes, for one use - recorded in the distributed cache under a
  distributed lock, so several instances need both configured - and for one container, name, directory and size, and the
  upload is made as the one who asked for it, under the container's own rules. Behind a gateway that does not forward the
  original host, `SiteMcpFileOptions.UploadBaseUrl` names the address to start the link with and
  `api/site-admin/files/upload/*` is routed through. See [Files](docs/en/files.md).
- **A theme can link binary files of its own.** The new file container `theme-assets` holds what a theme links and a
  picture or a document is not - an `.ico` and web fonts (`.woff2`, `.woff`, `.ttf`, `.otf`), whose type the
  content-based detection of `Dignite.Abp.BlobStoring.Pipeline` reads from their bytes. It is read publicly, like the other containers, and written with
  `SiteAdmin.Themes.Edit`, not the content permissions. The containers' provider has to be configured for it.
- **The check before a publish renders the pages.** The static check reads the templates but runs none, so a variable
  that does not exist or a partial that fails on one kind of content passed it and broke the first page a visitor
  opened. The check now also renders a sample of the pages with the working copy - each page's own address in every
  language, and a content of each type and language - and reports a template that fails at run time, or never calls
  `site_head`, as an error at its place (`ThemeIssue:RenderFailed`), and a sample cut short as a warning
  (`ThemeIssue:TrialRenderIncomplete`); a publish is refused for the same failures. It also reports an `include` that
  leaves out a named argument the partial reads (`ThemeIssue:IncludeArgumentMissing`). See
  [Checking the Theme](docs/en/rendering/scriban-templates.md#checking-the-theme).
- **A field's configuration is checked when it is saved.** A misspelled key (`Text.Multiline` for `Text.Mode`) was stored
  without a word and had no effect. `FieldManager` now checks the configuration against the keys the field type
  declares (`IFieldType.ConfigurationKeys`, Dignite.Abp.FlexFields 10.7.2): an unknown key, a value of the wrong kind and
  a missing required key are refused with every problem at once, and the error lists the valid keys. On an update, what
  is unchanged from what is stored is not checked, so an old field can still be renamed. The `Content`, `File` and `Seo`
  field types declare their keys (`FileExplorer.FileContainerName` is required), and `site_list_field_types` lists them
  as `configurationKeys`. See [Field Types](docs/en/field-types.md). **`FieldManager` takes
  `IFieldConfigurationValidator`: a derived class must add the parameter.**
- **A page has a description only when its author wrote one.** The description (`<meta name="description">`,
  `og:description`, a feed item's summary) was the SEO field's `metaDescription`, or else the next text field that had a
  value after the title: a case page with a `Year` field got `<meta name="description" content="2025">`, and a check
  could not tell. It is now the `metaDescription` and nothing else; without one there is no tag, and a feed item has no
  summary. **The title is unchanged**: the SEO field's `metaTitle`, else the first text field with a value, else the slug.
  A site that relied on the guess adds the SEO field to those content types. `FeedConsts.MaxSummaryLength` is removed, as
  nothing is cut any more. See [Head Metadata](docs/en/seo/index.md#head-metadata).
- **A file container says what it does to an image.** `site_list_file_containers` (and `FileContainerConfigurationDto`)
  report `imageMaxWidth`, `imageMaxHeight` and `compressesImages`, read from the container's own configuration, so a client
  knows that an image is shrunk to fit and re-encoded - its size is not the size it sent - and the numbers are the
  configured ones, whatever a host set.
- **A file field says what its value is, and refuses what is not one.** `site_list_field_types` gave `FileExplorer` no
  `valueShape`, so a client had to read the source to learn that the value is a list of file objects. It lists them now
  (`[].url`, `[].id`, `[].name`, ...), and a content is refused when a file field holds a plain string, a list of strings
  or an object with no `url` - such a value used to be stored and then rendered as no file at all. A file object, a list of
  them, an empty list and nothing are accepted; a stored value is never checked on read.
- A configuration value that reads as the kind a key asks for is accepted, a number written as text (`"100"`) included,
  as the admin UI sends it; the descriptions of `site_create_field`, `site_update_field` and the field type docs say so
  instead of promising that a value of the wrong type is refused.
- `site_preview` takes `maxHtmlLength`, to read the beginning of a large page.

- **A tenant or an AI client can now write the theme of a site in Scriban.** A theme is a set of files stored in the
  database per tenant: a path without an extension (`Default`, `blog/post`, `layouts/default`) is a Scriban template,
  one with an extension (`css/site.css`) a static file, and no folder is reserved. A page renders through the
  template whose path is its `Template` in the live release, and through the Razor view of that name when there is
  none, so Razor sites keep working unchanged. A page template chooses its layout in front matter
  (`+++` / `layout = "layouts/landing"` / `+++`, or `layout = "none"`), else uses the theme's default layout, a setting
  that starts as `layouts/default`; a new theme starts with that layout and an empty `css/site.css`. Templates run
  in a sandbox: they see data and a fixed set of functions, with limits on loops, recursion, regular expressions,
  output size and render time. Template output is HTML-encoded by default, like Razor: `site_head`, `render_field` and
  `body` are emitted raw, and `html_raw` marks a trusted value; a render that never calls `site_head` fails with
  `Site:090005`. The theme is managed over `api/site-admin/theme`, with the new `SiteAdmin.Themes`, `.Edit` and
  `.Publish` permissions, and over MCP with `site_list_theme_files`, `site_get_theme_file`, `site_save_theme_file`,
  `site_rename_theme_file`, `site_delete_theme_file`, `site_update_theme`, `site_check_theme`, `site_preview`,
  `site_publish_theme`, `site_list_releases`, `site_set_live_release` and `site_restore_release`. See
  [Scriban Templates](docs/en/rendering/scriban-templates.md). **A host whose `DbContext` implements `ISiteDbContext`
  must add `DbSet`s for `SiteTheme`, `SiteThemeFile`, `SiteRelease`, `SiteReleaseFile` and `SiteThemeBlob`, and a
  migration for the five new tables.**
- **A theme is edited in a working copy and published as a whole.** Saving a file changes only the working copy, in
  place, and may save a template that does not parse. A check reads the whole working copy and the pages' templates
  and reports errors - syntax, front matter, references by `include`, `asset_url` or `layout` to missing files or to
  the wrong kind of file, include cycles, a layout or a page without a layout that never calls `site_head` - and
  warnings, such as pages left to Razor and files nothing uses, each in the user's language. Publishing refuses any
  error (`Site:090002`), a working copy changed since its check (`Site:090003`) and a publish with nothing to publish
  (`Site:090010`), and otherwise freezes every file and the default layout into the next numbered release and makes it
  live in one step. Making an older release live is the rollback; restoring a release copies it back into the working
  copy. Renaming a file can rewrite the literal references to it. A page can be previewed with the working copy or with
  any release without publishing, over `GET api/site-admin/theme/preview` and `site_preview`; a preview needs
  `Dignite.Site.Public.Web` in the same application as the administration API, and fails with `Site:090006`,
  `Site:090007`, `Site:090008` or `Site:090009` when the path, the renderer, the render or the page's engine is not
  there.
- **Templates can share fragments and a theme can ship CSS and JavaScript.** `{{ include "blog/_card" }}` renders any
  template of the theme by its full path, in the context of the including template, with positional (`$1`) and named
  arguments; includes nest at most 10 deep (`SiteScribanOptions.MaxIncludeDepth`), a cycle fails with the chain, and
  the existing limits apply to the whole render. A static file is not parsed as Scriban and is served, unrendered, from
  the live release at `/site-assets/{path}`, with its content type, the content hash as `ETag`, and `nosniff`. The new
  template function `asset_url` writes its address with the SHA-256 of its content, `?v=...`, which is cached for a
  year: a release that changes the file changes the address, and an unchanged file keeps its address from one release
  to the next. See [Scriban Templates](docs/en/rendering/scriban-templates.md).
- **The admin UI has a Theme screen.** The working copy's files are a tree of their folders, marked new, modified or
  deleted against the live release; open files are tabs in a code editor (CodeMirror) that highlights templates as HTML
  and static files by their extension, saves with Ctrl+S and asks before overwriting someone else's save. Files can be
  created from a starting skeleton, renamed (optionally rewriting what refers to them) and deleted after seeing what uses
  them. The check runs beside the editor, and a finding opens its file at its line; for a page's template, a Fields panel
  above it lists the fields of the page's content types and inserts the Scriban that prints one at the cursor; **Publish** shows the errors and the
  changes and publishes with a comment, **Releases** makes an older release live or copies one back into the working
  copy, and **Set as default layout**, on a layout's own toolbar, sets the default layout. In the Pages screen, a page's template offers the theme's templates
  while still accepting a Razor view's name. The code editor is loaded with the screen, not in the application's initial
  bundle, and `@dignite/ng.site` gains six dependencies: `codemirror`, `@codemirror/lang-html`,
  `@codemirror/lang-css`, `@codemirror/lang-javascript`, `@codemirror/state` and `@codemirror/view`. See
  [Admin UI](docs/en/admin-ui.md).
- **The theme can be previewed in a browser.** **Preview** in the Theme screen, and in its release history, opens the
  site in a new tab with the working copy as saved, or with a release, for that browser only: a link signed with the
  application's Data Protection keys (`GET api/site-admin/theme/preview-link`) is exchanged for a cookie, and for two
  hours every page and static file renders with that theme, under a banner with an exit, with `no-store` and `noindex`;
  a template that fails shows its error. Visitors keep seeing the live release, and the working copy is read only by an
  in-process hook, never over the public API. Several instances serving the site must share one Data Protection key
  ring. See [Scriban Templates](docs/en/rendering/scriban-templates.md#in-a-browser).
- **A Scriban template can read the content types of any page, and the definitions of their fields.** `find_page`
  returns a page by its name with its content types, and `field_definitions` the definitions of fields, keyed by field
  name, with their configuration, named as the field type stored it (`Select.Options`, an option's `Text` and
  `Value`). `field_definitions` resolves only fields that a content type of the render names, and at most 100 at a
  time. See [Pages and Field Definitions](docs/en/rendering/scriban-templates.md#pages-and-field-definitions).

### Changed

- **A file address no longer carries `?__tenant=`.** `FileDescriptorDto.Url`, and so what a file field, the SEO
  share image, a CKEditor image and a branding logo store, is now `/api/site-public/files/{container}/{blob}`:
  the endpoint serves the file of the tenant the request resolves to, by the host name or however the
  deployment resolves tenants, like every other public request. Addresses stored before keep their
  `?__tenant=` and keep working; nothing is migrated. **`SiteFileUrl.Build` lost its `tenantId` parameter.** The
  admin UI's previews, which load a file with a plain `<img>` request from the `SiteAdmin` API's host, name the
  signed-in tenant themselves (`SiteFileUrlService.toDisplay`, and inside the CKEditor field), without saving it;
  `absoluteFileUrl` takes the tenant as a third parameter and `relativeFileUrl` is its inverse.
- **The results of the content tools of MCP name things and leave out what a client cannot use.** `site_create_content`
  and `site_update_content` return where the content is (page, content type, language, slug, status, publish time) and
  `storedFields`, the names of the values kept, instead of the content with the body it has just been sent;
  `site_list_contents` returns the same for each row and the field values only with `includeFieldValues`;
  `site_resolve_path` and the content type tools answer with names, not ids or audit columns. **A client that read the
  old fields has to read `site_get_content` for the values.** `ContentDto` has two new members, `PageName` and
  `ContentTypeName`, filled by the administration side, so that naming them needs no more than the permission to read
  contents (empty from the public one, like `Url`).
- **Chinese, Japanese and other non-Latin text is written as it is in rendered pages.** The default `HtmlEncoder`
  passes only Basic Latin, so a title or a description came out as `&#x...;` entities: the same page, larger, and a
  `<title>` nobody could read in the source. `SitePublicWebModule` now lets every Unicode range through; markup
  characters are still encoded. It was set in the host before; every host of Site gets it now.
- **Publishing a theme is two steps in the domain.** `SiteThemeManager.PrepareAsync` agrees to the working copy as it was
  checked and `PublishAsync(publication, comment)` publishes it, so that the application renders the pages between them
  without checking the theme again; `PublishAsync(theme, comment, fingerprint)` is both without the render. **A derived
  `SiteThemeAdminAppService` takes `SiteThemeTrialRenderer`, `ContentAdminAppService` takes `IPageRepository` and
  `IContentTypeRepository`, `FileTools` takes an optional `IHttpContextAccessor`, and `SiteAdminAppService` has
  `RequestCancellationToken`: a derived class that declares its own must hide or drop it.**
- **A theme preview reports as the template's failure exactly what the renderer found wrong with the theme.** A
  template that does not parse, a layout that is not a template of the theme and output past
  `SiteScribanOptions.MaxOutputLength` now raise `ScribanRenderException` (an `InvalidOperationException`); the
  preview - `SiteThemePreviewRenderer`, and the error page a previewed page shows - reports it, a `TimeoutException`
  and a `ScriptRuntimeException` as `Site:090008`, and lets any other exception propagate as it is, rather than
  presenting every `InvalidOperationException` (a disposed service, a `DbContext` used twice at once) and every
  business exception a service threw as the template's fault. A preview rendered for a call that was cancelled stops
  rendering: `ISiteThemePreviewRenderer.RenderAsync`'s token now reaches the render. **`ScribanPageRenderer.RenderAsync`
  takes an optional `CancellationToken`, and its `RenderTemplateAsync` takes the parsed `Template` after the file: a
  derived renderer that overrides it must add the parameter.**

- **`SelectFieldOptionsProvider` is removed.** It returned the options of a `Select` field, found through a page by
  name. A Razor view reads them from `IPagePublicAppService.FindByNameAsync`, for the page's content types, and
  `IFieldPublicAppService.GetListAsync`, for the field's definition, as `new SelectConfiguration(field.Configuration.ToFieldConfiguration()).Options`
  (`ToFieldConfiguration` is in `Dignite.Site.Public.Application.Contracts.Routing`); a Scriban template uses
  `find_page` and `field_definitions`. See [Select Options](docs/en/rendering/template-localization.md#select-options).

- **`Dignite.Site.Public.Web` API changes a host that subclasses or constructs these types must follow.**
  `SiteRenderController` takes a fourth constructor parameter, `SiteLiveThemeProvider`. `ContentListTagHelper`
  now takes `(IRazorPartialRenderer, ContentListQuery)`, and its query logic moved to the new `ContentListQuery`
  service. `SiteRenderController.CultureScopedViewResult` was renamed `CultureScopedResult` and wraps any
  `IActionResult`. `ScribanRenderScope` takes a third constructor parameter, a `SiteThemeRenderSet`, and
  `ScribanSandbox.CreateContext` takes an optional `ITemplateLoader`.
- **The Admin UI documentation and the `@dignite/ng.site` README now say what `provideSite()` costs a host's initial
  bundle.** It has to run at application-config level, so everything it registers - CKEditor included - is downloaded
  on first paint, whether or not any content type has a rich-text field and whether or not the Site screens are ever
  opened. Registering Site added roughly 950 KB (about 170 KB gzipped) to the initial bundle of an ABP admin
  application, so a host that enforces a bundle budget may need to raise it. See [Admin UI](docs/en/admin-ui.md). The
  behavior itself is unchanged.
- **The admin UI now says what deleting a page or a field takes with it.** Both asked the generic "Are you sure you
  want to delete 'x'?". Deleting a page also deletes every content type defined on it and every content of those
  types, in every language; deleting a field removes its value from every content across the site. Neither can be
  undone from the admin UI, and the MCP tools already said so in their descriptions. The texts are in the `en`,
  `zh-Hans` and `ja` localization files; other cultures fall back to English.

### Fixed

- **Static files and library files set no cookies.** The host's tenant and localization handling put `Set-Cookie`
  (`__tenant`, `.AspNetCore.Culture`) on every response, a theme's static file at `/site-assets/` (`Cache-Control: public,
  max-age=31536000, immutable`) and a library file at `/api/site-public/files/` (`public, max-age=86400`) included: a shared
  cache may refuse a response that sets a cookie, or keep it and hand the cookie of one visitor's language and tenant to
  every visitor after. Those two responses carry none now. Pages are unchanged.

- `contents` with a `page_no` of more than about twenty-one million no longer fails the render with an invalid-request
  error from the content service, whose skip count overflowed: the page number is capped where the skip count still
  fits, and a page past the end lists nothing, as before.

- **A deleted page, content type, field or content no longer keeps its name from being used again.** Deleting only
  marks the row deleted, and the duplicate check ignores it, so creating a page with the same name or route (or a
  content type, field or content with a name or slug that was freed this way) was accepted and then rejected by the
  database with a unique-constraint error - for tenant data; host rows were never affected. The unique indexes on pages
  (`TenantId`, `Route` and `TenantId`, `Name`), content types, fields and contents now cover live rows only. **Consuming
  applications using the EF Core provider need to apply one migration** (`Site_FilterUniqueIndexesBySoftDelete` in the
  host project): it only drops and recreates those five indexes and does not touch any data.
- **The `zh-Hans` admin UI no longer falls back to English for the Site settings and three error messages.** The
  labels and descriptions of the nine Site settings (enabled languages, primary domain, `llms.txt`, the three robots
  switches, the site name and the two logos), the default site name, and the errors for deleting or renaming the
  platform preset field (`Site:030002`, `Site:030003`) and for a missing primary domain (`Site:050001`) had no
  `zh-Hans` text. Nothing to configure.
- **The documentation no longer says Site can run on MongoDB.** `Dignite.Site.MongoDB` holds the repositories of the file
  library only; pages, content types, fields and contents have an Entity Framework Core implementation and no other, so
  Site needs an Entity Framework Core database. Getting Started and the package table in the overview said otherwise.
  No code changed.
- **A content type's field arrangement no longer shows a blank row for a field that was deleted.** Deleting a field
  leaves its usage in the content types that arranged it (it is skipped when contents are read, as documented), and
  the editor had nothing to show for it: a row with no name and no type, but live toggles. The row now says "Deleted
  field" and that it has no effect, and its toggles are off; the remove button was already there. Nothing is cleaned up
  for you: remove the row and save the content type. The content type API still returns such usages.

### Migrate

- **Existing roles do not have the new permissions.** Run the host's `--migrate-database` (or its migrator): its seed grants
  every permission, `SiteAdmin.Languages` and `SiteAdmin.Languages.Update` among them, to the `admin` role of the host
  and of each tenant. A role of another name is granted them in the permission dialog.
- **A host needs Setting Management's data store**, as `Dignite.Site.Domain` now depends on `Volo.Abp.SettingManagement.Domain`:
  the `Volo.Abp.SettingManagement.EntityFrameworkCore` (or MongoDB) module and the migration of its table. A host built on
  an ABP application template has both. Without them no setting can be read at all, because the module replaces ABP's
  setting definition store with one built on a repository that nothing provides.
- **A host that uploads through links configures Data Protection keys, a distributed cache and a distributed lock** shared
  by its instances, a provider for the `theme-assets` container, and routes `api/site-admin/files/upload/*` to Site.

## [1.0.1] - 2026-10-29

### Changed

- **abp-modules is now `10.7.1`** (was `10.7.0`), for the NuGet packages and for `@dignite/ng.flex-fields(-ckeditor)` (the ranges, the resolution and the lockfile, so only one copy of `@dignite/ng.flex-fields` is installed). `Dignite.Abp.AspNetCore.Mcp` 10.7.1 adds the scope to the MCP endpoint's `401` challenge (`WWW-Authenticate: Bearer resource_metadata="…", scope="…"`, from `ScopesSupported`, which Site already sets) and moves the MCP SDK to `ModelContextProtocol.AspNetCore` 2.3.0. A client that found no scope in the challenge could fall back to every scope the authorization server lists and be refused; now it is told. Nothing to configure.
- **The user documentation is now `docs/`, in the [ABP Docs module](https://abp.io/docs/latest/modules/docs)
  format, and the design documents are in `dev-docs/`.** `docs/en/` covers getting started, the content model
  (pages and routing, content types and fields, contents, field types), files, settings, rendering (templates,
  multilingual sites, template texts), SEO (head metadata, sitemap and feeds, robots.txt and llms.txt), the MCP
  server (connecting AI clients, the tools) and the admin UI, and is versioned by the release tags. The overall
  design and the file library's internals moved to `dev-docs/`; the Codex setup for the local host became the
  general "Connecting AI Clients" page. The README's links are absolute now, since it is packed into every
  NuGet package and nuget.org does not resolve relative links.

## [1.0.0] - 2026-10-15

The first stable release, and the first published to nuget.org (`Dignite.Site.*`) and npmjs
(`@dignite/ng.site`); every earlier version was a pre-release on GitHub Packages only. From here on the
version follows Semantic Versioning on its own numbers, not ABP's - the rules and the ABP / abp-modules
compatibility table are in the README's "Versioning" section.

### Changed

- **abp-modules is now the stable `10.7.0`** (was `10.0.0-rc.29`), for both the NuGet packages
  (`DigniteAbpModulesVersion`) and `@dignite/ng.flex-fields` / `@dignite/ng.flex-fields-ckeditor`.
- **CKEditor moves to `ckeditor5` 49 and `@ckeditor/ckeditor5-angular` 12**, the versions
  `@dignite/ng.flex-fields-ckeditor` 10.7.0 depends on. A host app that lists `ckeditor5` itself must take
  the same major, or it installs a second copy of the editor next to the adapter's.

### Fixed

- **Resized and compressed images are no longer jagged.** ABP's SkiaSharp provider samples nearest-neighbour
  by default, so every upload resize and `?Width=` downscale kept one source pixel per target pixel. It now uses
  linear sampling with linear mipmaps, and encodes at quality 85 instead of 75, since an image can be encoded
  twice (compress on upload, resize on read). Images stored before this release keep their old pixels.
- **The Angular admin's lists and editor no longer stay empty until an unrelated click (e.g. Search).**
  Pages, Fields, Contents, Content types and the content editor fetched their data on open, but the screen only
  showed it after something else triggered a refresh. Angular 22 made `OnPush` the default, so the host layout's
  wrappers (`abp-router-outlet`, the LeptonX layouts) are `OnPush`, and a plain-field write in an HTTP callback
  never marks them for check. The state these components load asynchronously - the list data, the dialogs'
  open/busy flags, and the editor's content types, languages, fields and "page's own address taken" flag - now
  lives in signals, and the five components are `OnPush`. The same fix covers the file picker's rename and move
  dialogs (they now close once the save succeeds), the options of the "Content reference" field and its list
  cell, and the upload size hint. No API or configuration change.
- **The Angular admin's content list now pages; before, only its first 10 contents were ever reachable.** The
  list asked the server for one page (`ListService`'s default 10) but rendered a plain table with no pager, so
  anything past the tenth content could not be opened from the list at all. It is now an `ngx-datatable` driven
  by ABP's `[list]` directive, like the other admin lists: a pager, the localized total, and a loading spinner.
  The page number survives the trip to the editor and back, along with the filters. Columns stay unsortable, so
  the server's `PublishTime desc, Id desc` order keeps pages from overlapping.
- **The content list's first load on a fresh visit no longer shows every language.** That query could go out
  before the site's default language had loaded, with no `cultureName` filter, while the language dropdown
  already showed the default. It now waits for the site schema.

## [0.1.0-preview.29] - 2026-10-14

### Changed

- **The `SiteAdmin.*` permissions now require the `Site.Enable` feature, so the admin menu goes away when it is off.**
  Every permission in the group (children included) carries `RequireFeatures(SiteFeatures.Enable)`: with the
  feature off they read as not granted, `application-configuration` stops listing them in `grantedPolicies`, and
  the Angular routes' `requiredPolicy` hides the Site menu. Before, only the Admin application services were
  gated, so the menu stayed visible and every click ended in an authorization error. Stored grants are kept and
  work again when the feature comes back on. `Dignite.Site.Admin.Application.Contracts` now references
  `Volo.Abp.Features`. The Public services are unchanged - they stay up with the feature off.

## [0.1.0-preview.28] - 2026-10-12

### Changed

- **Breaking: the file containers are renamed and `attachments` no longer takes pictures.** `site-images` is now
  `images` (`SiteFileContainerNames.Images`, otherwise unchanged) and `site-files` is now `attachments`
  (`SiteFileContainerNames.Default` is now `SiteFileContainerNames.Attachments`; `All` is `{ Images, Attachments }`).
  `attachments` accepts documents only - PDF, Word, Excel, PowerPoint, text, CSV and ZIP (`SiteFileTypes.Documents`),
  20 MB - and refuses a picture with `Dignite.Abp.BlobStoring:ContentTypeNotAllowed`; its image resize and
  compress contributors are gone, as no image can enter. Pictures already stored there stay in `attachments`
  and are still served. The public address keeps its prefix, `/api/site-public/files/{container}/{blob}`; only the
  container segment changes. The Angular constants `SITE_FILE_CONTAINER_NAMES`, `SITE_IMAGES_CONTAINER_NAME` and
  `OG_IMAGE_CONTAINER_NAME` changed value, and the MCP file tools list the new container names. A consumer such
  as Dignite.Cloud's SiteService must take the new names: its `SiteMcpFileOptions` container list and comment, and
  its database blob provider's `AbpBlobContainers` rows. See "Migrate" below.
- **Breaking: the file library's directories are folded into `Files` across all layers.** The `Directories/` folders of every project
  (Domain, Domain.Shared, EntityFrameworkCore, MongoDB, Admin.Application(.Contracts), Admin.HttpApi(.Client) and the tests)
  now live in the sibling `Files/` folder. Namespaces: `Dignite.Site.Directories` -> `Dignite.Site.Files` and
  `Dignite.Site.Admin.Directories` -> `Dignite.Site.Admin.Files`. The admin route `api/site-admin/directories` is now
  `api/site-admin/files/directories`, and the Angular proxy moved from `proxy/dignite/site/admin/directories` to
  `proxy/dignite/site/admin/files`. `IDirectoryAdminAppService` and every type name are unchanged; a consumer (for example
  Dignite.Cloud's SiteService) must update its `using` directives and the Angular proxy import path. Permission names,
  localization keys, table names and error codes are unchanged.
- **The .NET dependencies from abp-modules now use NuGet packages at `10.0.0-rc.29`.**
  `DigniteAbpModulesVersion` in `common.props` pins FlexFields, BLOB storage and the MCP server.
  The solution, PR CI and release builds no longer require a sibling `abp-modules` checkout;
  restore uses public nuget.org without credentials. The packed-package restore check also
  uses nuget.org and the freshly built Site packages without a GitHub Packages read token.
- **Breaking: ABP Framework 10.7.0 (was 10.5.0), Angular 22 and `@abp/ng.*` 10.7.0 (were Angular 21 and 10.5.0),
  TypeScript 6, and abp-modules .NET packages `10.0.0-rc.29`.** Every `Volo.Abp.*` reference moved to 10.7.0 (with
  `Volo.Abp.Studio.Client.AspNetCore` 3.1.4 and LeptonX Lite 5.7.0 in the dev Host, and
  `Microsoft.Extensions.FileProviders.Embedded` 10.0.12, the version abp-modules resolves); a host must be on ABP
  10.7.0 or later. The Angular workspace and `@dignite/ng.site` follow ABP 10.7.0's own template: `@angular/*`
  ~22.2, `@abp/ng.*` ~10.7.0, `@abp/ng.theme.lepton-x` ~5.7.0, TypeScript ~6.0, `zone.js` ~0.16, `ng-zorro-antd`
  ~21.3.1 (on the 21 line, like `@angular/cdk` ~21.2, so `@abp/ng.components` resolves one copy), and
  `@dignite/ng.flex-fields(-ckeditor)` ^10.0.0-rc.28; the library's peer ranges are `@abp/ng.*` ~10.7.0 and
  `@angular/*` ^22.0.0. Every component declares `ChangeDetectionStrategy.Eager` (Angular 22 changed the
  default; ABP calls this a temporary compatibility measure), and the tsconfigs write out `strict: false` and
  `strictTemplates: false`, the defaults TypeScript 6 and Angular 22 changed. CI runs Node 22.23.2 (Angular 22
  needs `^22.22.3 || ^24.15.0 || >=26`).
  - Site now names abp-modules' module classes with their `Abp` prefix (`AbpFlexFieldsDomainModule`,
    `AbpBlobStoringPipelineModule`, ...), as published in the rc.29 .NET packages.
- **Breaking: the file library stores through ABP 10.7's BLOB pipeline (`Dignite.Abp.BlobStoring.Pipeline` /
  `.Imaging`) instead of the removed `Dignite.Abp.FileStoring` and its `IFileStorer`.** See
  [dev-docs/site-files.md](dev-docs/site-files.md#the-upload-pipeline).
  - The container policy in `SiteAdminApplicationModule` is now contributors, in the package's order: `MaxSize`
    (20 MB / 10 MB), `AllowedContentTypes`, `ImageResize` (4096 / 1920, no minimum) and `ImageCompress`. The
    allowed types are **MIME types matched against the detected content**, from the new `SiteFileTypes` table
    in `Dignite.Site.Domain.Shared` (the same extensions as before: jpg/jpeg/png/gif/webp; pdf, doc/docx,
    xls/xlsx, ppt/pptx, txt, csv, zip); the admin API's `FileContainerConfigurationDto.AllowedFileTypeNames`
    still reports extensions, mapped back through that table, so the DTOs and the MCP tools are unchanged.
  - `FileDescriptorManager` is the caller around the pipeline: it buffers the upload once (capped at the
    container's `MaxSize`), detects the type from the bytes and reconciles it with the file name, hashes it,
    and **dedups before writing**: an upload whose bytes a live descriptor already owns becomes a reference
    and no blob is written. `FileDescriptor.Hash` is the SHA-256 of the *upload* (a re-upload of an original
    that an earlier version resized will not dedup against the stored copy); `Size` is the stored length, read
    back for images. A new blob is named with 32 hex digits plus the canonical extension of
    its detected type (from `SiteFileTypes`, never the uploader's extension); blobs stored earlier keep their
    extension-less names and addresses.
  - The imaging provider is SkiaSharp (`Volo.Abp.Imaging.SkiaSharp`), referenced by `Dignite.Site.Admin.Application`
    and `Dignite.Site.Public.Application`, so a host gets a working resizer without choosing one; nothing in
    Site references ImageSharp any more. On Linux a host also needs `SkiaSharp.NativeAssets.Linux` (the dev
    Host and the EF Core tests reference 3.119.0).
  - Behaviour that changed with it: uploaded JPEG/PNG/WebP are re-compressed when that comes out smaller; the
    decode guard admits 8192 x 8192 and 50 M pixels (was 4096 x 4096 and 16 M); the public read endpoint's
    `?Width=&Height=` resize is provider-agnostic and serves a picture the provider cannot resize (a GIF under
    SkiaSharp) as stored instead of failing.
  - Error codes: `Dignite.Abp.File:0001`-`0005` and `Dignite.Abp.FileStoring.Imaging:0001`-`0006` are replaced
    by `Dignite.Abp.BlobStoring:ContentTooLarge` / `ContentTypeMismatch` / `ContentTypeNotAllowed` and
    `Dignite.Abp.BlobStoring.Imaging:ImageTooLarge` / `ImageTooSmall` / `ImageDecodeTimeout` /
    `ImageProcessingFailed`. The on-request resize reports a requested size beyond its bound as `ImageTooLarge`.

### Fixed

- **The ABP 10.7 upgrade added `AbpBackgroundJobs.CompletionTime` (and changed its index) without a Host migration.**
  The dev Host's new migration `Site_AbpBackgroundJobsCompletionTime` adds the column.

### Migrate

- **Container names in stored data.** The dev Host's EF Core migration `Site_RenameFileContainers` renames the
  containers in `SiteFileDescriptors` and `SiteDirectoryDescriptors`, in every stored address
  (`SiteContents.FlexFields`, plain and JSON-escaped, and the `Site.Branding.*` settings) and in the field
  definitions (`SiteFields.Configuration`: a file field's `FileContainerName`, a CKEditor field's
  `ImagesContainerName`). Any other database runs the SQL Server equivalent below, in the database holding Site's
  tables (the `AbpSettings` statements in the database holding settings):

```sql
-- Repeat the block for each pair: (N'site-images', N'images') and (N'site-files', N'attachments').
DECLARE @old nvarchar(64) = N'site-images', @new nvarchar(64) = N'images';
DECLARE @oldPath nvarchar(200) = N'/api/site-public/files/' + @old + N'/',
        @newPath nvarchar(200) = N'/api/site-public/files/' + @new + N'/';
DECLARE @oldEscaped nvarchar(400) = REPLACE(@oldPath, N'/', N'\/'),
        @newEscaped nvarchar(400) = REPLACE(@newPath, N'/', N'\/');

UPDATE [SiteFileDescriptors] SET [ContainerName] = @new WHERE [ContainerName] = @old;
UPDATE [SiteDirectoryDescriptors] SET [ContainerName] = @new WHERE [ContainerName] = @old;

UPDATE [SiteContents] SET [FlexFields] = REPLACE([FlexFields], @oldPath, @newPath)
    WHERE CHARINDEX(@oldPath, [FlexFields]) > 0;
UPDATE [SiteContents] SET [FlexFields] = REPLACE([FlexFields], @oldEscaped, @newEscaped)
    WHERE CHARINDEX(@oldEscaped, [FlexFields]) > 0;
UPDATE [AbpSettings] SET [Value] = REPLACE([Value], @oldPath, @newPath)
    WHERE [Name] LIKE N'Site.Branding.%' AND CHARINDEX(@oldPath, [Value]) > 0;
UPDATE [AbpSettings] SET [Value] = REPLACE([Value], @oldEscaped, @newEscaped)
    WHERE [Name] LIKE N'Site.Branding.%' AND CHARINDEX(@oldEscaped, [Value]) > 0;

-- Field definitions: with the double quotes, so a longer name that contains the old one cannot match.
UPDATE [SiteFields] SET [Configuration] = REPLACE([Configuration], N'"' + @old + N'"', N'"' + @new + N'"')
    WHERE CHARINDEX(N'"' + @old + N'"', [Configuration]) > 0;
```

- **Blob store.** The blobs are not moved by the migration; rename their containers to match.
  - Filesystem provider: rename the two folders under `{BasePath}/host/` and under every
    `{BasePath}/tenants/{tenantId}/`: `site-images` to `images`, `site-files` to `attachments`.
  - Database provider (for example Dignite.Cloud's SiteService):
    `UPDATE [AbpBlobContainers] SET [Name] = N'images' WHERE [Name] = N'site-images';` and
    `UPDATE [AbpBlobContainers] SET [Name] = N'attachments' WHERE [Name] = N'site-files';`.
  - Pictures that were already in `site-files` stay readable in `attachments`; only new picture uploads are
    refused there. Move such a picture to `images` by uploading it again.

## [0.1.0-preview.27] - 2026-10-10

### Changed

- **`@dignite/ng.site` shows Site's images in the read-only rich-text view when the UI is served from another
  origin than its API.** `ff-ckeditor-view` (a content list cell, say) rendered the stored HTML as is, so a
  relative `<img src="/api/site-public/files/...">` did not load. The new `siteCKEditorDisplayContributor`,
  registered by `provideSite()` under `CKEDITOR_DISPLAY_CONTRIBUTORS`, puts the `SiteAdmin` API's host in
  front of those `src` values (double- or single-quoted; `href` is left alone) before the view renders them;
  nothing saved carries the host. An Angular host needs `@dignite/ng.flex-fields` and
  `@dignite/ng.flex-fields-ckeditor` `^10.0.0-rc.27` for that hook.

## [0.1.0-preview.26] - 2026-10-10

### Changed

- **Breaking: Site file addresses are relative; no host is stored any more.** `FileDescriptorDto.Url` - what
  the admin API and the MCP tools hand out, and what a file field, the SEO share image, a CKEditor image and
  a branding logo store - is now `/api/site-public/files/{container}/{blob}?__tenant=`, without the scheme
  and host of the request it came in on, the way CmsKit hands out `/api/cms-kit/media/{id}`. Moving the
  public site, the API or a gateway to another host no longer leaves stored addresses pointing at the old
  one. See [docs/en/files.md](docs/en/files.md#addresses).
  - `SiteFileUrl.Build(containerName, blobName, tenantId)` lost its `baseUrl` parameter; the new
    `SiteFileUrl.Absolutize(url, baseUrl)` puts a relative address on a base URL and returns an absolute one
    as is.
  - `FileDescriptorDto.Url` is filled by the application service's mapper, so an in-process caller of
    `IFileAdminAppService` gets it too. `FileAdminController.WithUrl` and the MCP tools'
    `SiteMcpFileUrlBuilder` are gone.
  - `og:image` puts a relative value on the site's primary domain (`SiteUrlContext.BaseUrl`, the origin the
    canonical URL uses); `HeadMetadataBuilder.ReadOgImage` takes the `SiteUrlContext` as a third parameter.
    Nothing else Site emits carries a file address (feeds, `llms.txt` and the sitemap have none).
  - `@dignite/ng.site` shows a relative address from the `SiteAdmin` API's host
    (`environment.apis.SiteAdmin.url`, new `SiteFileUrlService`): file previews, the file picker and modal,
    the SEO share image. In a CKEditor field the new `siteCKEditorConfigContributor` (registered by
    `provideSite()` under `CKEDITOR_CONFIG_CONTRIBUTORS`) does the same inside the editor - absolute in its
    model, relative in the data it hands out - so what the editor saves stays relative. `@dignite/ng.flex-fields(-ckeditor)` move to `^10.0.0-rc.26` for that
    hook.

### Fixed

- **The `0.1.0-preview.25` data migration missed file addresses stored in JSON-escaped form.**
  `SiteContents.FlexFields` is JSON, and the serializer may write `/` as `\/`, so some values hold
  `http:\/\/host\/api\/file-explorer\/files\/...`. The plain `REPLACE` in `Site_MigrateFileExplorerData` (and
  in the preview.25 SQL below) cannot match that spelling, so those addresses - typically on home and list
  pages - kept pointing at the removed `/api/file-explorer/files/` route. The new EF Core migration
  `Site_MigrateFileExplorerEscapedPaths` rewrites the escaped spelling too, in `SiteContents.FlexFields` and
  the `Site.Branding.*` settings. It is a separate migration because `Site_MigrateFileExplorerData` already
  shipped; databases that ran it still need this one. If you applied the preview.25 SQL by hand instead, run
  the supplement below.

```sql
-- Escaped form (\/api\/...). In SQL Server a backslash is an ordinary character in a string literal.
-- In the database holding Site's contents:
UPDATE [SiteContents] SET [FlexFields] = REPLACE([FlexFields], N'\/api\/file-explorer\/files\/', N'\/api\/site-public\/files\/')
    WHERE [FlexFields] LIKE N'%\/api\/file-explorer\/files\/%';
-- In the database holding AbpSettings:
UPDATE [AbpSettings] SET [Value] = REPLACE([Value], N'\/api\/file-explorer\/files\/', N'\/api\/site-public\/files\/')
    WHERE [Name] LIKE N'Site.Branding.%' AND [Value] LIKE N'%\/api\/file-explorer\/files\/%';
```

### Migrate

- **Stored addresses.** The dev Host's new EF Core migration `Site_RelativeFileUrls` strips the host from
  the addresses already stored, in `SiteContents.FlexFields` and the `Site.Branding.*` settings, plain and
  JSON-escaped. It lists the hosts to strip (only the Host's own `https://localhost:44315`), so another
  database runs the script below with **its own** hosts: every scheme + host an address was ever handed
  out on - the public site, the web gateway the admin UI talks to, the MCP endpoint's host. Run it after
  the `[Unreleased]` "Fixed" supplement above if that one is still pending. For SQL Server:

```sql
-- 1. Which hosts are stored? Shows the 60 characters before the first address in each row; repeat with
--    N'%:\/\/%\/api\/site-public\/files\/%' and N'\/api\/site-public\/files\/' for the escaped form, and on
--    [AbpSettings].[Value] (WHERE [Name] LIKE N'Site.Branding.%').
SELECT TOP 100 SUBSTRING([FlexFields], CHARINDEX(N'/api/site-public/files/', [FlexFields]) - 60, 83)
FROM [SiteContents] WHERE [FlexFields] LIKE N'%://%/api/site-public/files/%';

-- 2. Strip them. In the database holding Site's contents, with your hosts in @hosts (no trailing slash).
--    In SQL Server a backslash is an ordinary character in a string literal.
DECLARE @hosts TABLE ([Host] nvarchar(400));
INSERT INTO @hosts VALUES (N'https://your-public-host'), (N'http://your-web-gateway');
DECLARE @host nvarchar(400), @plain nvarchar(500), @escaped nvarchar(1000);
DECLARE hosts CURSOR LOCAL FAST_FORWARD FOR SELECT [Host] FROM @hosts;
OPEN hosts;
FETCH NEXT FROM hosts INTO @host;
WHILE @@FETCH_STATUS = 0
BEGIN
    SET @plain = @host + N'/api/site-public/files/';
    SET @escaped = REPLACE(@plain, N'/', N'\/');
    UPDATE [SiteContents] SET [FlexFields] = REPLACE([FlexFields], @plain, N'/api/site-public/files/')
        WHERE CHARINDEX(@plain, [FlexFields]) > 0;
    UPDATE [SiteContents] SET [FlexFields] = REPLACE([FlexFields], @escaped, N'\/api\/site-public\/files\/')
        WHERE CHARINDEX(@escaped, [FlexFields]) > 0;
    FETCH NEXT FROM hosts INTO @host;
END;
CLOSE hosts;
DEALLOCATE hosts;
-- In the database holding AbpSettings, the same loop with these two UPDATEs instead:
--  UPDATE [AbpSettings] SET [Value] = REPLACE([Value], @plain, N'/api/site-public/files/')
--      WHERE [Name] LIKE N'Site.Branding.%' AND CHARINDEX(@plain, [Value]) > 0;
--  UPDATE [AbpSettings] SET [Value] = REPLACE([Value], @escaped, N'\/api\/site-public\/files\/')
--      WHERE [Name] LIKE N'Site.Branding.%' AND CHARINDEX(@escaped, [Value]) > 0;

-- 3. Check: both should be 0, and every row still valid JSON.
SELECT COUNT(*) FROM [SiteContents]
WHERE [FlexFields] LIKE N'%://%/api/site-public/files/%' OR [FlexFields] LIKE N'%:\/\/%\/api\/site-public\/files\/%';
SELECT COUNT(*) FROM [SiteContents] WHERE [FlexFields] IS NOT NULL AND ISJSON([FlexFields]) = 0;
```

  The migration's `Down` does nothing: the hosts are gone, and a relative address works on the earlier
  version too. An address copied by hand outside these two places (a template, a theme setting) is not
  rewritten; it keeps working as long as its host does.
- **Public web app.** It has to serve `/api/site-public/files/{**}` on its own origin, since pages now
  render the relative address. A host running Site in-process already does. A public web app that calls
  Site through `Dignite.Site.Public.HttpApi.Client` (with `AbpHttpClientWebModule`) is answered by the
  generated proxy controller, without `ETag` or `Cache-Control`; add a dependency on
  `SitePublicHttpApiModule` (package `Dignite.Site.Public.HttpApi`) so its `FilePublicController` replaces
  the proxy controller and serves the file with the caching headers, fetching it through the client proxy.
  That module brings the other `site-public` controllers along, which replace their proxy controllers in
  the same way.
- **Gateway.** Unchanged: keep routing `GET`/`HEAD` `/api/site-public/files/{**}` to the service running
  Site - the admin UI shows files from the `SiteAdmin` API's host.
- **Primary domain.** `og:image` is now made absolute on `Site.PrimaryDomain`; check it is set to the public
  site, as it already must be for canonical URLs.
- **Angular host.** Bump `@dignite/ng.flex-fields` and `@dignite/ng.flex-fields-ckeditor` (and a
  `resolutions` pin, if any) to `^10.0.0-rc.26`. Nothing else: `@dignite/ng.site` reads the `SiteAdmin`
  entry it already needs in `environment.apis`, and `provideSite()` registers the CKEditor contributor.

## [0.1.0-preview.25] - 2026-10-10

### Changed

- **Breaking: the file library is Site's own; Dignite.FileExplorer is gone.** abp-modules `10.0.0-rc.25`
  keeps only the upload pipeline (`Dignite.Abp.FileStoring`, `IFileStorer`); the file browser, its data
  and its API moved here, under Site's namespaces, tables, permissions and routes (see
  [dev-docs/site-files.md](dev-docs/site-files.md)):
  - Domain: `Dignite.Site.Files.FileDescriptor` / `FileDescriptorManager` / `IFileDescriptorRepository`
    and `Dignite.Site.Directories.DirectoryDescriptor` / `DirectoryManager` /
    `IDirectoryDescriptorRepository`, in `Dignite.Site.Domain`, with EF Core and (new) MongoDB
    repositories. `FileDescriptorManager` stores bytes through `IFileStorer` - the type is detected from
    the content, never the uploader's claim, and content that contradicts its extension is refused - and
    keeps only the rows and the content dedup on top.
  - Tables `FeFileDescriptors` / `FeDirectoryDescriptors` are renamed `SiteFileDescriptors` /
    `SiteDirectoryDescriptors`; the column `Md5` (which always held a SHA-256) is `Hash`; `CellName` and
    `EntityId` are dropped with the file grid and entity-authorization handlers that used them. The
    unique hash indexes now cover live rows only, so re-uploading the bytes of a deleted file no longer
    fails. The blob containers (`site-files`, `site-images`) and every stored blob are unchanged.
  - Admin API: `api/site-admin/files` and `api/site-admin/directories` (`IFileAdminAppService`,
    `IDirectoryAdminAppService`, remote service `SiteAdmin`) replace `api/file-explorer/files` and
    `api/file-explorer/directories`. The container-configuration endpoint is
    `GET api/site-admin/files/containers/{containerName}`. The by-entity endpoints and the file grid
    (cells) are not carried over. Only `SiteFileContainerNames` are accepted (`Site:080001` otherwise).
  - Reading a file is a new anonymous endpoint, `GET`/`HEAD`
    `api/site-public/files/{containerName}/{blobName}` (plus `.../download/...`, `?Width=&Height=` for
    images), serving Site's containers only, with `ETag`, `Cache-Control: public, max-age=86400`,
    `X-Content-Type-Options: nosniff` and `304` on a matching `If-None-Match`. `FileDescriptorDto.Url` (admin
    API, MCP) points here.
  - Permissions: `FileExplorer.File.Management` is gone - `SiteAdmin.Contents` now lists and manages
    everyone's files; upload/update/delete stay on `SiteAdmin.Contents.Create/Update/Delete` per container.
    The file services are behind the `Site.Enable` feature like the rest of the admin surface.
  - Error codes: directories `Site:070001`-`Site:070007`, files `Site:080001`-`Site:080002` (in
    `SiteResource`) replace `Dignite.FileExplorer:*`.
  - MCP: the `file_explorer_*` tools are `site_*` tools of `Dignite.Site.Mcp` -
    `site_list_file_containers`, `site_list_files`, `site_get_file`, `site_upload_file`,
    `site_update_file`, `site_delete_file`, `site_list_directories`, `site_create_directory` - with
    `SiteMcpFileOptions` (both Site containers by default) instead of `FileExplorerMcpOptions`. A host no
    longer loads `FileExplorerMcpModule`. `site_upload_file` has no `mimeType`, `cellName` or `entityId`
    parameter; `site_update_file` no `cellName`.
  - The file field type is `Dignite.FlexFields.Site.Files.FileFieldType` (with `FileFieldConfiguration`);
    its registration key `FileExplorer` and configuration keys `FileExplorer.FileContainerName` /
    `FileExplorer.UploadFileMultiple` are unchanged, so stored fields keep working. Its server-side view
    is Site's own (`Views/Shared/FlexFields/FileExplorer.cshtml`; CSS classes `flex-field-view-file` /
    `flex-field-value-file`).
  - The template helper `FileExplorerImageUrl.Sized(...)` is `SiteFileUrl.Sized(...)` (namespace
    `Dignite.Site.Public.Templating` for templates, `Dignite.Site.Files` elsewhere). It still sizes a
    pre-migration `/api/file-explorer/files/` address, for this version only.
- **Breaking (Angular): `@dignite/ng.site` no longer depends on `@dignite/ng.file-explorer` or
  `@dignite/ng.flex-fields-file-explorer`.** The file picker, the browsing modal, the upload and preview
  components and the file field type are its own (`site-file-*` components, `FILE_FIELD_TYPE`, registered
  by `provideSite()`), calling `api/site-admin/files` through the regenerated `SiteAdmin` proxies;
  previews load from the public read endpoint. `provideSite()` also registers
  `SiteCKEditorUploadProvider` as `CKEDITOR_UPLOAD_PROVIDER`, so CKEditor image uploads go into Site's
  file library. `@dignite/ng.flex-fields` and `-ckeditor` are bumped to `^10.0.0-rc.25` (the first
  version with `CKEDITOR_UPLOAD_PROVIDER`). A host app drops the `FileExplorer` entry from
  `environment.apis`.

### Migrate

The dev Host applies all of this with `host/migrate-database.ps1`: `Site_AbsorbFileExplorer` (schema,
renames - never drop and recreate) and `Site_MigrateFileExplorerData` (data). Another host on another
database has to do the same; EF Core's own diff would drop and recreate the tables, so do not scaffold
it - for SQL Server:

```sql
-- Schema: rename, don't recreate. Adjust the names if your Fe*/Site* prefixes differ.
ALTER TABLE [FeFileDescriptors] DROP CONSTRAINT [FK_FeFileDescriptors_FeDirectoryDescriptors_DirectoryId];
ALTER TABLE [FeDirectoryDescriptors] DROP CONSTRAINT [FK_FeDirectoryDescriptors_FeDirectoryDescriptors_ParentId];
DROP INDEX [IX_FeFileDescriptors_TenantId_ContainerName_EntityId] ON [FeFileDescriptors];
DROP INDEX [IX_FeFileDescriptors_ContainerName_Md5] ON [FeFileDescriptors];
DROP INDEX [IX_FeFileDescriptors_TenantId_ContainerName_Md5] ON [FeFileDescriptors];

EXEC sp_rename N'[FeDirectoryDescriptors]', N'SiteDirectoryDescriptors';
EXEC sp_rename N'[FeFileDescriptors]', N'SiteFileDescriptors';
EXEC sp_rename N'[PK_FeDirectoryDescriptors]', N'PK_SiteDirectoryDescriptors', N'OBJECT';
EXEC sp_rename N'[PK_FeFileDescriptors]', N'PK_SiteFileDescriptors', N'OBJECT';

ALTER TABLE [SiteFileDescriptors] DROP COLUMN [CellName], [EntityId];
EXEC sp_rename N'[SiteFileDescriptors].[Md5]', N'Hash', N'COLUMN';

EXEC sp_rename N'[SiteDirectoryDescriptors].[IX_FeDirectoryDescriptors_ParentId]', N'IX_SiteDirectoryDescriptors_ParentId', N'INDEX';
EXEC sp_rename N'[SiteDirectoryDescriptors].[IX_FeDirectoryDescriptors_TenantId_ContainerName_CreatorId_ParentId]', N'IX_SiteDirectoryDescriptors_TenantId_ContainerName_CreatorId_ParentId', N'INDEX';
EXEC sp_rename N'[SiteFileDescriptors].[IX_FeFileDescriptors_ContainerName_BlobName]', N'IX_SiteFileDescriptors_ContainerName_BlobName', N'INDEX';
EXEC sp_rename N'[SiteFileDescriptors].[IX_FeFileDescriptors_DirectoryId]', N'IX_SiteFileDescriptors_DirectoryId', N'INDEX';
EXEC sp_rename N'[SiteFileDescriptors].[IX_FeFileDescriptors_TenantId_ContainerName_BlobName]', N'IX_SiteFileDescriptors_TenantId_ContainerName_BlobName', N'INDEX';
EXEC sp_rename N'[SiteFileDescriptors].[IX_FeFileDescriptors_TenantId_ContainerName_CreationTime_CreatorId_DirectoryId]', N'IX_SiteFileDescriptors_TenantId_ContainerName_CreationTime_CreatorId_DirectoryId', N'INDEX';
EXEC sp_rename N'[SiteFileDescriptors].[IX_FeFileDescriptors_TenantId_ContainerName_ReferBlobName]', N'IX_SiteFileDescriptors_TenantId_ContainerName_ReferBlobName', N'INDEX';

ALTER TABLE [SiteDirectoryDescriptors] ADD CONSTRAINT [FK_SiteDirectoryDescriptors_SiteDirectoryDescriptors_ParentId]
    FOREIGN KEY ([ParentId]) REFERENCES [SiteDirectoryDescriptors] ([Id]);
ALTER TABLE [SiteFileDescriptors] ADD CONSTRAINT [FK_SiteFileDescriptors_SiteDirectoryDescriptors_DirectoryId]
    FOREIGN KEY ([DirectoryId]) REFERENCES [SiteDirectoryDescriptors] ([Id]);

-- Live rows only: a deleted file keeps its hash and must not block the same bytes coming back.
CREATE UNIQUE INDEX [IX_SiteFileDescriptors_ContainerName_Hash] ON [SiteFileDescriptors] ([ContainerName], [Hash])
    WHERE TenantId IS NULL AND Hash <> '' AND IsDeleted = 0;
CREATE UNIQUE INDEX [IX_SiteFileDescriptors_TenantId_ContainerName_Hash] ON [SiteFileDescriptors] ([TenantId], [ContainerName], [Hash])
    WHERE TenantId IS NOT NULL AND Hash <> '' AND IsDeleted = 0;

-- Data: stored file addresses move to the public read endpoint (host and ?__tenant= unchanged).
-- In the database holding Site's contents:
UPDATE [SiteContents] SET [FlexFields] = REPLACE([FlexFields], N'/api/file-explorer/files/', N'/api/site-public/files/')
    WHERE [FlexFields] LIKE N'%/api/file-explorer/files/%';
-- In the database holding AbpSettings (the branding logos may point at a file):
UPDATE [AbpSettings] SET [Value] = REPLACE([Value], N'/api/file-explorer/files/', N'/api/site-public/files/')
    WHERE [Name] LIKE N'Site.Branding.%' AND [Value] LIKE N'%/api/file-explorer/files/%';
-- In the database holding permission grants:
DELETE FROM [AbpPermissionGrants] WHERE [Name] = N'FileExplorer.File.Management';
-- JSON-escaped addresses (\/api\/...) need the two extra UPDATEs under "Fixed" in [Unreleased].
```

After the `UPDATE` is applied, also check where else a file address may have been copied by hand (a
template, a theme setting) - `SiteFileUrl` still sizes the old path for this version, but the old route no
longer serves anything. With a dynamic permission store, the `FileExplorer` permission group and its
definition can be removed from `AbpPermissionGroups` / `AbpPermissions` as well.

Then:

- **Gateway**: route `GET`/`HEAD` `/api/site-public/files/{**catch-all}` to the service hosting Site, and
  `/api/site-admin/files/{**}`, `/api/site-admin/directories/{**}` with the other `site-admin` routes; the
  `/api/file-explorer/{**}` routes can go. Upload requests carry the file in the body (up to 20 MB plus the
  multipart envelope), so the route's body-size limit must allow it.
- **Host modules**: drop `FileExplorerMcpModule` and `Configure<FileExplorerMcpOptions>` (narrow
  `SiteMcpFileOptions.Containers` instead if needed), any `[ReplaceDbContext(typeof(IFileExplorerDbContext))]`
  and its `DbSet`s (the file DbSets are now on `ISiteDbContext`), and the `Dignite.FileExplorer.*` /
  `Dignite.Abp.FlexFields.FileExplorer*` package references.
- **Templates**: `FileExplorerImageUrl.Sized(...)` becomes `SiteFileUrl.Sized(...)`.
- **Angular host**: remove `@dignite/ng.file-explorer` and `@dignite/ng.flex-fields-file-explorer` (and
  their `resolutions`), bump `@dignite/ng.flex-fields(-ckeditor)` to `^10.0.0-rc.25`, drop
  `provideFileExplorerFieldType()` if the host registered it itself, and drop the `FileExplorer` entry in
  `environment.apis`.
- **MCP clients**: allow-lists and saved prompts that name `file_explorer_*` tools need the `site_*` names.

## [0.1.0-preview.24] - 2026-10-09

### Added

- **`Site.Enable` feature gates the management surface**
  ([#80](https://github.com/dignite-projects/site/pull/80)). `SiteFeatures.Enable` is defined by the new
  `SiteFeatureDefinitionProvider` (a toggle, visible to clients) and enforced with `[RequiresFeature]` on
  the `SiteAdminAppService` base class, so every Admin application service - and the MCP tools, which
  only call those services through their interfaces - is refused for a tenant or edition that has the
  feature off. The Public application services are deliberately not gated: they answer anonymous
  requests, which carry no `editionid` claim, so an edition-granted feature would read as off for every
  visitor and take the published site down. The default is **on**, so existing deployments keep their
  admin surface with no action; a host that wants Site to be opt-in overrides the default to `false` in
  its own `FeatureDefinitionProvider` and grants the feature per edition or tenant. A reflection test
  fails when an Admin application service is not gated.
- A Japanese (`ja`) localization resource for Site, covering every key of the English resource,
  including the new feature texts. Other locales still fall back to English.

### Changed

- **Bumped `@dignite/ng.flex-fields`, its `-ckeditor` and `-file-explorer` adapters and
  `@dignite/ng.file-explorer` from `^10.0.0-rc.17` to `^10.0.0-rc.22`** in `angular/package.json`
  (Host dev app, including its `resolutions` pins), `angular/projects/site/package.json` (published
  library) and `angular/yarn.lock`.

## [0.1.0-preview.23] - 2026-10-04

### Changed

- **Breaking: every MCP tool name now starts with `site_`**, and `get_site_schema` is `site_get_schema`
  (`site_list_contents`, `site_create_content`, …; the `site://schema` resource is unchanged). The MCP
  server is now shared with other modules' tools - `Dignite.FileExplorer.Mcp`'s, to begin with - and the
  C# SDK silently keeps only the first of two same-named tools, so each module owns a name prefix and the
  server refuses to start on a collision. MCP clients configured with the old names (permission
  allow-lists, saved prompts) need the new ones.
- **Breaking: `Dignite.Site.Mcp` contributes tools to the shared server instead of hosting one.**
  Transport, the `/mcp` endpoint, `tools/list` permission filtering, the structured error envelope and
  server info moved to `Dignite.Abp.AspNetCore.Mcp` (abp-modules), which `SiteMcpModule` now depends on.
  `SiteMcpOptions` is gone: a host sets the route and server name with `Configure<AbpMcpServerOptions>`
  and the RFC 9728 discovery metadata with `AddAbpMcpAuthenticationDiscovery`. The error envelope's JSON
  shape is unchanged.
- The dev Host also loads `Dignite.FileExplorer.Mcp`, exposing the `site-images` and `site-files`
  containers, so a client can upload an image and reference its URL from a content field over the same
  connection.

### Fixed

- **Creating a content with an unrecognized language tag reported an internal error.** `ContentManager`
  passed the culture straight to `CultureNameNormalizer.Normalize`, whose `ArgumentException` every API
  surface - the admin API and MCP alike - can only show as "an internal error occurred". It now throws
  `ContentCultureNotRecognizedException` (`Site:040007`), a business error naming the culture, so the
  caller - an AI client especially - knows which argument to fix.
- **MCP requests were authorized against the token's original claims, not ABP's dynamic claims.** The
  endpoint named the MCP authentication scheme on its policy, which makes ASP.NET Core re-authenticate
  through it and replace the principal `UseDynamicClaims` had already refreshed - so a role removed after
  a token was issued kept working on `/mcp` until the token expired. The endpoint now uses the default
  policy, and only the 401 challenge is MCP-specific.

## [0.1.0-preview.22] - 2026-09-27

### Added

- **Templates and the host's layout get the site's language rules**
  ([#75](https://github.com/dignite-projects/site/issues/75)). A host rendering more than one language no
  longer restates `Site.EnabledLanguages`'s rules itself. In `Dignite.Site.Public.Web`:
  - `SiteLanguageContext`: the current site's languages, read once per request, and the language the
    request is in, taken from its path by the same rule routing uses.
  - In-site links written as `~/...` are rewritten into the current page's language (`SiteLinkTagHelper`,
    on wherever `@addTagHelper *, Dignite.Site.Public.Web` is): `<a href>`, `<area href>`,
    `<form action>`, and `formaction` on `<button>`/`<input>`. `Url.SiteContent("~/...")` does the same in
    code. Paths under `SiteLanguageOptions.ExcludedPathPrefixes` (default `/Account`, `/Abp`, `/api`,
    `/connect`, `/swagger`, `/Error`, `/.well-known`) and file-like paths are left alone. On a
    single-language site no link changes.
  - `SiteLanguageSwitcher`: for each language, the current page's translation (from its hreflang
    alternates), or that language's home page when there is none, both as the request's PathBase plus a
    site path. Data only; the markup and labels are the host's.
  - An opt-in redirect of `/` to the visitor's language (`SiteLanguageOptions.RedirectHomeToVisitorLanguage`):
    302, with a cookie the host's switcher writes taking precedence over `Accept-Language`, whose tags
    match through their parent cultures and then a shared root language, never across scripts.
    Same-origin navigations are never redirected, and the response varies by all three headers.
  - Every view MVC renders now falls back to the site's default language for template texts, not only
    Site pages.

  Nothing goes into the host's pipeline: two global MVC filters load the languages after tenant
  resolution. Usage: [docs/en/rendering/languages.md](docs/en/rendering/languages.md).
- `HreflangAlternateDto.Path`: each alternate's site-relative path, for linking within the host the
  visitor is on.
- `RouteMatchDto.EnabledCultureNames`: every language the site serves, in configured order, on every
  match.

### Changed

- `SiteSettings` moved from `Dignite.Site.Domain` to `Dignite.Site.Domain.Shared`, in the same
  `Dignite.Site.Settings` namespace, so `Public.Web` reads `SiteSettings.EnabledLanguages` instead of a
  copied string.
- The enabled-languages parser and the culture-prefix rules moved into `Dignite.Site.Domain.Shared` as
  `SiteLanguages` (`Dignite.Site.Seo`). `SiteLanguageProvider` and `SiteUrlContext` forward to it, with no
  change in routing, sitemap, feeds or head metadata. `SiteUrlContext` also exposes it as `Languages`.
- `Page.NormalizeRoute` forwards to the new `PageRoute.Normalize` in `Dignite.Site.Domain.Shared`.
- `SiteRenderController.CultureScopedViewResult` no longer takes the default culture: the site's default
  language for template texts is set around every view by `SiteLanguageResultFilter`, Site pages
  included.

## [0.1.0-preview.21] - 2026-09-27

### Added

- **`<site-head-metadata>` writes a route's `<head>` tags** (`SiteHeadMetadataTagHelper`, in
  `Dignite.Site.Public.Web`). Every host rendering through Site had to turn `HeadMetadataDto` into
  description, canonical, robots, `og:*`, `twitter:card`, hreflang and x-default by hand. It takes the
  metadata plus the template's own `title` (for `og:title`) and `fallback-description` (used only when
  the content has none), and `current-page`/`page-query-key` for a paged list: beyond page 1 the
  canonical, `og:url`, every hreflang alternate and x-default carry the page number. `<title>`, charset
  and viewport stay with the host's layout.
- **A site's templates can have their own texts in every language, per tenant**
  ([#73](https://github.com/dignite-projects/site/issues/73)). Texts a template shows that are not content -
  a Select option's name, a label, an archive heading - live in JSON files next to the templates:
  `/Sites/Localization/{culture}.json` for the host, `/Sites/{tenantName}/Localization/{culture}.json` for a
  tenant, in ABP's `{"culture", "texts"}` format. Templates read them through the new
  `SiteTemplateResource` with `IStringLocalizer<T>`, `IHtmlLocalizer<T>`, or `IViewLocalizer` (which now
  reads that resource in any view under `/Sites/`), format arguments included. A text is looked up in the
  page's language, then each parent language (`zh-Hant-TW`, `zh-Hant`, `zh`), then the site's default
  language. A tenant never falls back to the host's texts. The template decides the keys; the new
  `GetOrDefault(key, fallback)` helper returns the template's own fallback, such as the option's Text, when
  a text is missing. Files are read through ABP's virtual file system: in development a saved file is
  picked up without a restart; embedded files need a redeploy, like the templates. A file that does not
  parse is logged and skipped. Usage: [docs/en/rendering/template-localization.md](docs/en/rendering/template-localization.md).
- `HeadMetadataDto.BaseMetaTitle`: the title before a filtered view's raw filter values were appended
  ("Blog" where `MetaTitle` is "Blog - engineering"), so a template can compose a localized title. The
  raw-value `MetaTitle` is unchanged and stays the fallback.
- `SiteRenderViewModel.FilterValues`: every route value the path captured, as captured, including the
  publish-time parts `FieldFilters` leaves out.
- `RouteMatchDto.DefaultCultureName`: the site's default language, on every match.

### Changed

- **The Seo field's share image is picked from the media library, and `og:image` is emitted at
  1200x630** ([#72](https://github.com/dignite-projects/site/issues/72)). The admin editor no longer
  has a free-text URL input: a button opens the FileExplorer modal on the `site-images` container
  (fixed, not a field setting) to upload or select one image, shown as a 1200x630 preview with a remove
  button. The stored value is unchanged - `ogImage` is still a URL string, the picked file's address -
  so no data moves, and an MCP client still writes a plain URL (the value shape's `ogImage` description
  now says so). A FileExplorer image is emitted as `og:image` with `?Width=1200&Height=630`, which
  FileExplorer crops to exactly that size; an external address is emitted as written.
  `@dignite/ng.site` now depends on `@dignite/ng.file-explorer` directly.
- `FileExplorerImageUrl.Sized` moved to `Dignite.Site.Domain.Shared` (`Dignite.Site.Files`), so the
  server-side `og:image` and the templates size images the same way.
  `Dignite.Site.Public.Templating.FileExplorerImageUrl` stays as the templates' entry point and forwards
  to it.

### Fixed

- `FileExplorerImageUrl.Sized` dropped the address's whole query string, including the `__tenant`
  parameter FileExplorer issues its addresses with. It now replaces only `Width`/`Height` and keeps
  every other parameter.
- **x-default pointed at the home page from every page.** Every cluster named the default-language
  home page as its x-default, so `/blog` and `/ja/blog` announced `/` - a different page, which never
  annotates them back, so search engines dropped the annotation. The design called for a
  language-neutral home page, but the default language is served without a prefix, so `/` is the
  default-language home page and no neutral one exists. x-default is now the default-language member
  of the page's own cluster (`/blog`, or `/blog/engineering` for a filtered view). It is left out when
  the cluster has a single language or no default-language member. `HeadMetadataBuilder` no longer
  takes `IPageRepository`.
- `HeadMetadataDto.OgType`/`TwitterCardType`'s doc comments gave the .NET enum names (`"Website"`,
  `"SummaryLargeImage"`) as examples. The values have always been the tag values themselves
  (`"website"`, `"summary_large_image"`), which a renderer writes as they are.

## [0.1.0-preview.20] - 2026-09-27

### Changed

- **A filtered view takes its `<head>` from the page's own content.** `/blog/engineering` or
  `/blog/2025/10` against `/blog/{category?:...}/{publishTime?:yyyy}/{publishTime?:MM}` resolves to the
  page with filter values, not to the empty-slug content `/blog` itself resolves to - so its title was
  `Page.DisplayName` (one admin-facing label, the same in every language) plus the filter, with no
  description or og:image at all. `HeadMetadataBuilder` now reads the page's own empty-slug content in
  the language being viewed, under the same visibility rule as the bare address, and uses it as the base:
  its SEO title (the filter still appended for a declared filtered view), description, og:image and
  noindex. Canonical and hreflang stay the filtered view's own. A page with no such content in that
  language is titled as before.

## [0.1.0-preview.19] - 2026-09-26

### Added

- **Template helpers for reading field values: `Dignite.Site.Public.Templating`** (in
  `Dignite.Site.Public.Web`, imported by its own and the Host's `Views/_ViewImports.cshtml`). A template
  had only `<flex-field-view>`, which renders a whole field by its type; anything else - a title as
  text, a category's label, a Matrix block's sub-field - each host had to write itself. These come from
  Dignite.Cloud.Web.Public, where they grew for exactly that reason, and carry no field names of their
  own: a template names the fields it reads.
  - `ContentTemplateExtensions`, on `ContentDto`, `ContentRenderViewModel` and a Matrix block's values
    (`JsonElement`): `GetText`, `GetTexts`, `GetFileUrl`, `GetMatrixBlocks`. Each reads a value the
    way it arrives - a `JsonElement` over HTTP, a plain CLR value in-process - and reads a value of the
    wrong shape as empty instead of throwing.
  - `GetSelectedOptions` on `ContentRenderViewModel`: a Select field's chosen options, value and
    label, with labels from the field's own definition in `Fields`. A value no option has any more
    comes back with the value as its label.
  - `SelectFieldOptionsProvider`: every option of a Select field, found through a page by name - for a
    category link bar, which has to list categories no content in view carries.
  - `FileExplorerImageUrl.Sized(url, width, height)`: a FileExplorer image at the size a template
    lays it out. Any other address is returned unchanged.
  - A new `Dignite.Site.Public.Web.Tests` project covers them, run by both workflows.

### Changed

- **A root-level route that requires a slug is no longer a home route.** `PageRoute.IsHomeRoute` now
  also requires the route not to demand a slug, so `/{slug}` and
  `/{slug:^(privacy-policy|terms-of-service|legal-disclosure)$}` are not home routes, while `/` and
  `/{slug?}` still are. Such a page gives each content its own root-level address, and none of them
  is served at `/`. This reverses the 0.1.0-preview.18 note that made `/{slug:...}` a home route. It
  follows through everywhere the home route is used: `PageDto.IsHomePage`,
  `SiteSchemaPageDto.IsHomePage`, `FindHomePageAsync` (hreflang x-default and the Home crumb), the
  sitemap's home priority, the llms.txt title, and the MCP `delete_page` message. Such a page can also
  have a parent now, where before `PageManager` silently cleared it.
- The Angular page list no longer has a Home page column, and the unused
  `DisplayName:Page.IsHomePage` localization key is gone. `PageDto.IsHomePage` stays.

## [0.1.0-preview.18] - 2026-09-26

### Added

- **A page's slug can carry a regex: `{slug:REGEX}`.** Every other route placeholder already took one;
  the slug did not, because `PageRoute.HasSlug` only recognized the literal `{slug}`/`{slug?}` tokens,
  so `{slug:...}` was treated as a decorative placeholder and the page had no content beneath it. It is
  now a mandatory slug that a request's slug segment must also match. The case it is for: a few
  contents that share one template, each at its own root-level address, e.g.
  `/{slug:^(privacy-policy|terms-of-service|legal-disclosure)$}`. A bare `/{slug}` would do the same,
  except that the page would then answer for every other root-level path as well.
  - `ContentManager` rejects a slug the regex does not match, on create and update, with the new
    `Site:040006` (`ContentSlugNotMatchingRouteException`). Without this check, such a content would get
    a sitemap, canonical and hreflang URL that the site answers with 404. `PageRoute.IsSlugAllowed` is
    the check, and it matches exactly the way the router does.
  - Changing a page's route to one whose regex excludes existing contents is not re-validated. This is
    the same rule as every other slug requirement: it applies to the next write of each content.
  - A slug takes no FORMAT: `IsValid` now rejects `{slug:FORMAT}` and `{slug:FORMAT:REGEX}`. A single
    `:` segment is still classified by its characters, so `{slug:about}` reads as a FORMAT and is
    rejected. Write the regex as `{slug:^about$}`. `{slug?:REGEX}` stays invalid.
  - The Admin content editor treats `{slug:REGEX}` as a required slug. Whether the slug matches is
    decided by the server, since a .NET pattern does not always mean the same thing in JavaScript.
  - A route whose own address is `/`, such as `/{slug:...}`, is a home route
    (`PageRoute.IsHomeRoute`), the same as `/{slug?}` has always been. The literal `/` page still wins
    `FindHomePageAsync` and the request for `/`.

### Fixed

- **A root-level template now resolves the URLs it builds.** `SiteRouteResolver` only considered pages
  at `/` when the request itself was `/`. So a content under `/{slug}` or `/{slug?}` got `/welcome`
  from `Page.BuildContentPath` in the sitemap, canonical and hreflang, and that URL answered 404. A page
  at `/` is now a candidate for a deeper request when its placeholders explain the whole path (tier 1).
  The truncated reading (tier 3) and the page-itself fallback are still withheld at `/`, so an unmatched
  path still misses instead of landing on the home page.

## [0.1.0-preview.17] - 2026-09-26

### Added

- **A second file container, `site-images` (`SiteFileContainerNames.Images`), for image fields.** It takes
  jpg/jpeg/png/gif/webp only, at most 10 MB, and scales an upload down to fit 1920×1920 (aspect ratio
  kept). An image-holding FileExplorer field should point its `FileContainerName` here. The Host's seeded
  WeChat QR field now does; fields that already exist keep pointing where they did.

### Changed

- **Each container's policy now lives in Site, not in the host.** `SiteAdminApplicationModule` sets the
  allowed types, size limit, image resizing and permissions of `site-files` and `site-images`; a host
  configures only the storage provider under the same name (`UseFileSystem`, `UseDatabase`, ...), which
  ABP merges onto that policy. A host that copied the old `SetAuthorizationConfiguration` block can drop
  it. `AddFileTypeCheckHandler`, `AddFileSizeLimitHandler` and `AddImageResizeHandler` only take effect
  the first time for a container, so a host calling them again is silently ignored; to override a value,
  set it through `GetFileTypeCheckConfiguration()` and its siblings instead.
- **BREAKING: `site-files` no longer accepts any file.** It takes the image types above plus pdf,
  doc(x), xls(x), ppt(x), txt, csv and zip, at most 20 MB; images are re-compressed, and scaled down if
  larger than 4096×4096. SVG, HTML and script files are rejected by both containers: files are publicly
  readable, so one that a browser renders and runs would be stored XSS on the site's own origin.
- An image wider or taller than 4096 px, or over 16 million pixels, is rejected rather than scaled down
  (`Dignite.Abp.FileStoring.Imaging:0003`) - that is `ImageResizeHandler`'s decode guard, which runs
  before any resizing. The same code comes back for an image that compresses unusually well (more than
  100 pixels per byte), although its message names only the dimension limits.

### Fixed

- **Editors can replace, delete and organize each other's files.** Update and delete used to be unset,
  which FileExplorer treats as "the uploader only", and directory creation was unset, which it treats as
  "nobody". They now follow `SiteAdmin.Contents.Update`, `.Delete` and `.Create`. Directories themselves
  are still private to whoever created them: FileExplorer lists and authorizes them by creator.

## [0.1.0-preview.16] - 2026-09-26

### Fixed

- **A content list filtered on a field now filters when Site is called over HTTP.** The field filters
  `ContentListTagHelper` builds from a route - the `news` of `/blog/news` against
  `/blog/{blog_category?}` - travel in `GetContentListInput.FlexFieldConditions`, and reached the
  service as `FlexFieldConditions[0]=Dignite.Abp.FlexFields.FlexFieldQueryCondition`. ABP's client
  proxy writes each item of a list parameter as its `ToString()`, which for an object is its type
  name, and nothing binds that back: every condition was dropped without an error and the list came
  back unfiltered. A host that runs the app services in-process, like the Host, never builds that
  URL, so only a deployment whose public web app calls Site through `Dignite.Site.Public.HttpApi.Client`
  saw it. `Dignite.Site.Common.HttpApi.Client` now writes each condition as indexed keys
  (`FlexFieldConditions[0].FieldId=...&FlexFieldConditions[0].Value=...`), for the Public and the Admin
  client alike. A date-range filter on a DateTime field was lost the same way; `publishTime` filters
  were not, since they travel as `PublishedAfter`/`PublishedBefore`.

## [0.1.0-preview.15] - 2026-09-26

### Added

- **`ci.yml` now checks that the Host's production build contains the stylesheets that components
  fetch by a fixed name.** The new `check-host-style-bundles.mjs` runs right after `yarn build` and
  requires `ng-zorro-antd-tree.css`, `ng-zorro-antd-select.css` and `ckeditor5.css` in
  `dist/Host/browser` under exactly those names. These are the `inject: false` entries that "Required
  global styles" in the library README requires. Neither way of getting them wrong fails a build.
  A missing entry only shows up at runtime, as an unstyled control or a blank CKEditor field. An
  `inject: true` entry works under `ng serve` and gets a hashed file name only in a production build,
  which is how preview.13's `ng-zorro-antd-tree.css` 404 loop went unnoticed. The failure message
  says which of the two happened. The list of names is maintained by hand: when a dependency starts
  fetching another bundle, the README and this step both need the new name.
- **Route placeholders can be optional.** A `?` right after the name marks any placeholder optional
  in all four shapes - `{name?}`, `{name?:FORMAT}`, `{name?:REGEX}`, `{name?:FORMAT:REGEX}` - and a
  request may then leave out its whole path segment. One list page can now answer a category, a
  year and a year/month archive from a single route:
  `/news/{news-category?:^(news|tutorials)$}/{publishTime?:yyyy:^\d{4}$}/{publishTime?:MM:^(0[1-9]|1[0-2])$}`
  answers `/news/tutorials`, `/news/2026` and `/news/2026/08`. An optional placeholder must fill a
  whole segment on its own; every one but the last needs a `:REGEX`, since that is what decides
  which segment belongs to which placeholder; a route may have at most four. Unlike the truncated
  reading a deep route gets, these addresses still resolve when another page shares the same
  address. A content URL leaves out an optional segment the content has no value for, so
  `/blog/{category?}/{slug}` builds `/blog/my-post` for a content without a category. `{slug?}` keeps
  its existing meaning.
- **An address a page's route declares is now indexable, with a canonical URL of its own.**
  `/news/tutorials` or `/news/2026/08` against a route that spells them out is a category or archive
  landing page: canonical at itself, no `noindex`, titled `<page> - <values>` (e.g.
  `News Home - tutorials / 2026 / 08`), with hreflang pointing at the same filtered path in each
  language. A truncated reading - `/news/2026-07` read off `/news/{publishTime:yyyy-MM}/{slug}` -
  keeps `noindex` and a canonical to the bare page, as does a declared address whose date filter is
  incomplete (`/news/08`), since its list is unfiltered. `RouteMatch.IsTruncated` tells the two apart.
  These addresses are not added to the sitemap.

### Changed

- **BREAKING: tenant view overrides now resolve from `/Sites/{tenantName}/...` instead of
  `/Tenants/{tenantName}/...`** (`TenantViewLocationExpander`), and a host with no resolved tenant
  reads `/Sites/...` instead of `/Tenants/...`. The folder is the surface template authors work in,
  and a tenant is a site in this product's terms. Move any overrides under `/Tenants` to `/Sites`.
  Nothing fails if you don't: the lookup silently falls back to the default views and the overrides
  are ignored.
- **BREAKING: `HeadMetadataBuilder.BuildHreflangAlternatesAsync` takes a new `declaredFilterValues`
  parameter.** Only a subclass overriding this protected method is affected; add the parameter to
  the override.
- **A date filter now has to spell out a period from the year down, or it does not filter.** A lone
  `{publishTime:MM}` used to be read as that month of the current year, so its meaning changed every
  January. It, and any other gap (a day with no month), is now dropped as a filter. For a
  DateTime-typed business field, `ContentListTagHelper` drops such a filter too, instead of falling
  back to an `Equals` condition on the raw text.

### Fixed

- **A page route can now reference any field by name, including names with `_` or `-`.** Route
  placeholder names were limited to letters and digits, starting with a letter, while a field name
  may contain `_` and `-` and may start with a digit (`my_field`, `post-article`, `2026-report`). A
  field with such a name could be created but not used in a route: `/blog/{my_field}/{slug}` was
  rejected as an invalid route. A placeholder name now starts with a letter or digit and may
  contain letters, digits, `_` and `-`. That covers every legal field name, plus uppercase for
  camel-cased system properties such as `publishTime`. Both characters are unambiguous in a name
  because a name always ends at the first `}` or `:`, so `{slug}-{title}` still parses as before.
  The content editor's URL preview reads names by the same rule.
- **A route with the same field in several date parts now filters on the period they form
  together.** `/news/{publishTime:yyyy}/{publishTime:MM}` captured as `2025/08` filtered on each part
  alone, the last one winning, and `08` alone was read as August of the current year - so
  `/news/2025/08` listed August 2026. The parts are now parsed as one date: August 2025.
- **A route whose own address is the root no longer captures an empty value there.** `/{category}`
  answered `/` with `category` set to an empty string, which marked the home page `noindex` and
  reached the list as an empty-string filter. `/` now resolves to the page itself.

## [0.1.0-preview.14] - 2026-09-23

### Changed

- **The content list's page filter is now a tree picker.** It was a flat `<select>`, which listed
  child pages with nothing to say which section each sat under. The new `site-page-tree-select`
  renders the page hierarchy in an `abp-tree` dropdown, built like flex-fields' `ff-tree-search` so
  it matches a `Tree` field's filter in the same bar. `@dignite/ng.site` now imports
  `@abp/ng.components/tree` itself, so `@abp/ng.components` (`~10.5.0`, the same range
  `@dignite/ng.flex-fields` declares, so the two dedupe) is added to its `dependencies` - it used to
  arrive only transitively through flex-fields. No host change: `abp-tree` loads the
  `ng-zorro-antd-tree` bundle the README already requires.

## [0.1.0-preview.13] - 2026-09-23

**BREAKING for hosts consuming `@dignite/ng.site`:** three entries in the host app's `angular.json`
`styles` array must change - add `ckeditor5` (`inject: false`), and switch `ng-zorro-antd-select`
and `ng-zorro-antd-tree` to `inject: false`. The library README's "Required global styles" section
lists the exact entries; the reasons are under Changed and Fixed below.

### Changed

- **Bumped `@dignite/ng.flex-fields`, its `-ckeditor` and `-file-explorer` adapters and
  `@dignite/ng.file-explorer` from `^10.0.0-rc.16` to `^10.0.0-rc.17`** in `angular/package.json`
  (Host dev app, including its `resolutions` pins) and `angular/projects/site/package.json`
  (published library). The library's floor has to move, not just the Host's: the field arrangement
  picker now imports `FlexFieldsStyleLoader`/`NZ_SELECT_STYLE`, which first ship in rc.17. This also
  picks up rc.17's `DateTimeViewComponent` fix - `Date`/`Month`-mode fields no longer show a time part
  in read-only views.

  rc.17 stops compiling third-party CSS into the flex-fields packages and has the host serve it under
  a fixed bundle name instead, so the Host's `angular.json` changed with it:

  - **`ckeditor5` is new** (`node_modules/ckeditor5/dist/ckeditor5.css`, `inject: false`).
    `@dignite/ng.flex-fields-ckeditor` used to inline CKEditor's stylesheet; without this entry every
    CKEditor field renders as blank space.
  - **`ng-zorro-antd-select` goes from `inject: true` to `inject: false`.** flex-fields' `Select`
    controls now fetch `ng-zorro-antd-select.css` by that literal name, and under the production
    `outputHashing: "all"` an injected entry is emitted as `ng-zorro-antd-select-<hash>.css` - the
    fetch would 404 and log a missing-bundle error on every page with a Select field, even though the
    rules were on the page anyway. `FieldArrangementComponent` renders an `nz-select` of its own, so
    it now requests the same bundle through the same `FlexFieldsStyleLoader` in `ngOnInit`, the way
    `abp-tree` loads `ng-zorro-antd-tree.css`, rather than leaning on the injected `tree-select` and
    `auto-complete` bundles happening to contain the select rules too.

  **Hosts consuming `@dignite/ng.site` need the same two `angular.json` changes** - the library
  README's "Required global styles" section now lists them.

### Fixed

- **In a production build, any page rendering `<abp-tree>` requested `ng-zorro-antd-tree.css` in an
  unbroken loop of 404s.** The Host declared that bundle with `inject: true` - and the library README
  told every consuming host to do the same - so under `outputHashing: "all"` it was emitted as
  `ng-zorro-antd-tree-<hash>.css`, while `abp-tree` fetches the literal `ng-zorro-antd-tree.css` when
  it initializes. `abp-tree` passes no retry limit to ABP's `LazyLoadService.load`, whose
  `retryWhen` therefore never gives up, and ABP's error handler removes the failed `<link>` which the
  retry immediately re-inserts, so the browser fetches again: a replica of that path made 176
  requests in three seconds. It stops only when the tree is destroyed. The styles themselves were
  never missing - the hashed injected copy was on the page - which is why it went unnoticed.
  `ng-zorro-antd-tree` is now `inject: false`, the entry ABP's 7.0 migration guide prescribes, in the
  Host's `angular.json` and in the library README. Nothing here renders a bare `<nz-tree>` that
  needed the injected copy, and `nz-tree-select`'s own bundle carries its tree rules. **Hosts
  consuming `@dignite/ng.site` that copied the old README entry have the same loop** and need the
  same one-word change.

## [0.1.0-preview.12] - 2026-09-06

### Added

- **Seeded a `Matrix` and a `Table` field on the About page** (`about_highlights`,
  `about_milestones`). Neither composite field type appeared anywhere in the seed data before this -
  the only way to see one render was to hand-build a configuration in the admin UI first - which
  was worth fixing now specifically because Site no longer declares these types at all: they are
  flex-fields kernel built-ins as of `10.0.0-rc.16` (see below), and a seeded example is the
  cheapest standing check on that integration. `about_highlights` uses two block types (paragraph
  and stat) so the polymorphic-repeater shape is actually exercised rather than a single-block
  degenerate case; `about_milestones` is a year/event table. Both configurations and values are
  built from the kernel's own `MatrixConfiguration`/`TableConfiguration`/`InlineFieldDefinition`/
  `MatrixBlockValue`/`TableRow` types rather than hand-written dictionaries, so an upstream rename or
  reshape fails the build here instead of silently seeding something nothing can read.

### Changed

- **Bumped `@dignite/ng.flex-fields`, its `-ckeditor` and `-file-explorer` adapters and
  `@dignite/ng.file-explorer` from `^10.0.0-rc.15` to `^10.0.0-rc.16`** in `angular/package.json`
  (Host dev app) and `angular/projects/site/package.json` (published library), picking up
  flex-fields' new built-in `Matrix`/`Table` field types.

  Nothing else was needed for this: the packages resolve from public npmjs exactly as every prior
  bump did. Getting there took a detour worth recording, though, because the conclusion was to change
  the *dependency's* release rather than this repository.

  rc.16 was first published in abp-modules via `workflow_dispatch` only. That workflow mirrors a
  release to public npmjs only on a tag push, so rc.16 existed solely on GitHub Packages - and there
  under `@dignite-projects/*`, since GitHub Packages' npm registry requires the scope to equal the
  owning org login. Consuming it from here meant aliasing all four packages to
  `npm:@dignite-projects/<name>@<range>`, mapping that scope in `angular/.npmrc`, authenticating both
  workflows against it, and repointing `check-angular-package-duplicates.mjs` at the alias target's
  scope. All of that landed, and all of it is now reverted: pushing a `v10.0.0-rc.16` tag in
  abp-modules put the packages on npmjs, which removed the reason for any of it. The deciding
  argument was not effort but blast radius - a private-only dependency means every contributor needs
  a `read:packages` credential just to `yarn install`, and CI on a fork PR cannot have one at all,
  since GitHub does not pass secrets to fork-triggered runs.

  Two findings from the detour are worth keeping.

  **Yarn Classic will silently send no credential for an aliased package.** It picks the registry -
  and hence the auth token - for a *tarball* download by the scope of the name it knows the package
  by, which for an `npm:` alias is the **alias's** scope, not the target's. With only the target
  scope mapped, yarn fell back to the default registry, found the tarball's host didn't match, sent
  nothing, and GitHub answered `401 Unauthorized`. It reproduces only on a **cold** yarn cache - a
  warm one never downloads the tarball and never reaches that code path - so every local
  `yarn install` passed while two consecutive CI runs failed. The tell is in yarn's own output:
  `Resolving packages` succeeding and `Fetching packages` 401ing means auth works for metadata and
  the problem is the tarball path, i.e. not the credential.

  **A `${VAR}` placeholder in a committed `.npmrc` is a trap.** While a credential was needed it was
  briefly written that way, which made *every* yarn invocation in `angular/` fail with
  `Failed to replace env in config` whenever the variable was unset - including `yarn start`,
  `yarn build` and `yarn test`, none of which touch a registry. Credentials belong in the user-level
  `~/.npmrc`; the committed file names none.

  Along the way `release.yml`'s "Verify packed npm package installs and bundles cleanly" (`packed`
  mode) turned out to be genuinely fragile: it installs the *raw* packed `dist/site/package.json`, so
  it 404s on any flex-fields version not yet on npmjs - and it runs *after* the NuGet packages are
  pushed live, so that failure would leave a release half-published rather than merely failing.
  `verify-packed-npm-install.sh`'s `packed` mode now takes an optional token and, given one,
  redirects every `@dignite/*` dependency the tarball declares through its `@dignite-projects` alias
  via npm `overrides`, reading each range fresh from the tarball rather than hardcoding it. Nothing
  passes that token today; it is there for the next time a dependency is consumed before it reaches
  npmjs. Verified against a real packed tarball, with and without.

### Removed

- **Site's own `Matrix` and `Table` field types, superseded by flex-fields' kernel built-ins of the
  same name shipped in `10.0.0-rc.16`** (see the version bump above). abp-modules ported both types
  from `Dignite.FlexFields.Site` verbatim - registration keys, configuration keys
  (`Matrix.BlockTypes`/`Table.Columns`) and camelCase value shapes unchanged - so this is a pure
  deletion with no data migration: a content saved against Site's own `MatrixFieldType`/
  `TableFieldType` reads back identically against the kernel's.

  Deleted outright: the two field-type classes and their configuration/value types
  (`Dignite.FlexFields.Site.Matrix`/`.Table`), the `Matrix.cshtml`/`Table.cshtml` public-site views
  and their value readers, the Angular `matrix`/`table` field-type folders (config/control/view
  component trios, registration objects), and their two `Dignite.Site.Domain.Tests` files.

  **Also deleted, once confirmed dead**: `Dignite.FlexFields.Site`'s own
  `ICompositeFieldType`/`INormalizesValue`/`InlineFieldDefinition`/`InlineFieldValidator`/
  `CompositeFieldNesting` - abp-modules ported these four kernel-facing contracts too, byte-for-byte
  identical in `Dignite.Abp.FlexFields.Abstractions`. Every file that used to reference Site's copies
  (`FieldManager.CheckNestingDepth`, `FieldAdminAppService.GetFieldTypesAsync`,
  `ContentManager.NormalizeFieldValue`, `SeoFieldType`) already carried a `using Dignite.Abp.FlexFields;`
  alongside `using Dignite.FlexFields.Site;`, so deleting Site's copies compiled with no code changes
  there at all - C#'s enclosing-namespace lookup simply fell through to the kernel's identical types.
  This was not optional: `dotnet build` against abp-modules' current `main` (which this workspace
  already path-references) failed with three `CS0104` ambiguous-reference errors the moment both
  copies existed side by side, independent of anything else in this change.

  Left that implicit fallback alone rather than papering over it, though: `FieldManager.cs` and
  `ContentManager.cs` still carried a now-dead `using Dignite.FlexFields.Site;` (nothing in either
  file needs anything else from that namespace any more), and all three files' bare
  `CompositeFieldNesting`/`INormalizesValue`/`ICompositeFieldType` references depended on which
  `using` directives happened to still compile, with nothing marking that they now mean the kernel's
  types specifically. Both fixed: the dead usings are gone, and all three references are now
  fully-qualified as `Dignite.Abp.FlexFields.*`, so a future Site-local type reusing one of these
  names fails loudly (`CS0104`) rather than being silently shadowed. Also fixed in passing:
  `IHasValueShape.cs`'s own `<see cref="ICompositeFieldType"/>` doc reference, left dangling by the
  deletion since that file has no kernel `using` to fall back on, is now fully-qualified too; and
  `FieldTypeDto.Composite`'s doc comment, which still explained itself in terms of the now-deleted
  Angular designer plumbing, now names its real remaining consumer (`FieldTools.ListFieldTypesAsync`,
  which hands the DTO straight to MCP/AI clients) and the kernel move.

  `IHasValueShape` and `FieldValueShapeProperty` stay - abp-modules has no equivalent, and
  `SeoFieldType` (which stays) is their only consumer.

  On the Angular side, `composite-nesting.ts` and `inline-field-definition.ts` were consumed only by
  the now-deleted `matrix-config`/`table-config` components, so they're gone too - along with
  `SiteReferenceDataService.getCompositeFieldTypeNames()` and `FieldsComponent`'s cache-warming call
  for it, which had no remaining caller once those two config editors were deleted.
  `route.provider.ts`'s `provideFlexFields(...)` call dropped its explicit `MATRIX_FIELD_TYPE`/
  `TABLE_FIELD_TYPE` arguments - the same call already registers flex-fields' `BUILT_IN_FIELD_TYPES`,
  which now includes both.

  Localization: the `FieldType:Matrix`/`FieldType:Table`, `Matrix:*`, `Table:*` and
  `Validate:Matrix:*`/`Validate:Table:*` keys were removed from `FlexFieldsSite`'s `en.json`/
  `zh-Hans.json` - abp-modules' CHANGELOG confirms the same keys now live in flex-fields' own
  `FlexFields` resource, in all four of its shipped cultures.

  **Test coverage gap left by deleting `MatrixFieldType_Tests.cs`/`TableFieldType_Tests.cs`**: those
  were the only tests in this repo exercising Matrix/Table behavior, and `ci.yml` deliberately never
  runs abp-modules' own tests (see its "Run domain tests" step comment) - so without something new
  here, a regression in the kernel's ported `Normalize`/`Validate` would get no CI signal in this
  repo at all, surfacing only at runtime for a Site admin. Not re-testing the kernel's own internals
  (abp-modules' test suite already does, more thoroughly) - two new `FieldAdminAppService_Tests`
  cases instead prove *Site's own* integration points still reach the kernel's Matrix/Table
  correctly: `Should_Report_Matrix_And_Table_As_Composite` (the fully-qualified
  `is Dignite.Abp.FlexFields.ICompositeFieldType` check in `FieldAdminAppService.GetFieldTypesAsync`
  still finds them) and `Should_Create_A_Matrix_Field_Through_The_Kernels_Composite_Field_Type`
  (`FieldManager.CheckNestingDepth`'s full chain - resolve, cast, `GetInlineFields`, measure depth -
  still resolves and succeeds for an empty block-type list).

  Verified rather than assumed: `dotnet build` (0 errors) and every `dotnet test` project that ran
  before this change still passes after it (252/317/15/12 across Domain/EntityFrameworkCore/
  HttpApi.Client/Mcp - EntityFrameworkCore's count includes the two new cases above), including
  `FieldAdminAppService_Tests.Should_Report_Value_Shape_Only_For_Field_Types_With_A_Fixed_Composite_
  Value`'s `byName["Matrix"].ValueShape.ShouldBeNull()` assertion, unmodified - the kernel's
  `MatrixFieldType` still doesn't implement `IHasValueShape`, so the assertion holds for the same
  reason it always did. `yarn build:site`, `yarn build` (Host), `yarn ng test site` (29 tests) and
  both `check-angular-package-*` scripts pass unchanged.

### Fixed

- **The Host dev seed no longer leaves newly-added fields orphaned on an already-seeded database.**
  Adding `about_highlights`/`about_milestones` above only verified against a throwaway database;
  against a real, already-migrated one (this repo's own dev `Host.db`), the seed's own idempotency
  worked against it - `GetOrCreateContentTypeAsync` found the `about` content type already present
  and returned it untouched, so both fields were created and left attached to nothing. Attaching
  "fields created this run" doesn't cover this case either, since the fields were created by an
  earlier run of the *old* code, before this content-type-append logic existed, and so predate the
  run entirely.

  Replaced that with "attached to no content type anywhere", computed once at the start of
  `SeedAsync` and kept current as the run attaches more. A field with zero usages anywhere is
  specific enough to this failure mode to touch automatically for a local dev convenience seed; a
  field still in use elsewhere is left alone either way, and new usages are appended after the
  current highest `Order` so a deliberate arrangement isn't reshuffled. Verified against this repo's
  own dev `Host.db` in the exact broken state reported: the two fields moved from unattached to
  `Order` 2/3 on About, a second run made no further change, and a from-scratch database still gets
  all four fields in one pass.

## [0.1.0-preview.11] - 2026-09-05

### Added

- **`check-angular-package-deps.mjs` gained a second check: the peers of everything the package
  installs.** The existing check only sees the specifiers `@dignite/ng.site` itself emits, which is
  why it passed `0.1.0-preview.10` - the dangling `@abp/ng.components/tree` import came from
  `@dignite/ng.flex-fields`, and flex-fields *did* declare `@abp/ng.components`, just as a
  `peerDependency`. `--legacy-peer-deps` installs no peers at any depth, so a peer declared by a
  transitive dependency is absent unless something else pulls it in as a real dependency or the host
  already has it.

  The new check walks the transitive `dependencies` closure of the built `dist/site` - what
  `--legacy-peer-deps` will actually install, 195 packages today - and requires every non-optional
  peer anywhere in it to be either inside that closure or named in `@dignite/ng.site`'s own
  `peerDependencies` (the host baseline this library declares it needs). Peers marked
  `"optional": true` are skipped; a package in the closure whose manifest cannot be read fails the
  run rather than being skipped, because an unread manifest is unchecked peers.

  It runs in `ci.yml` as well as `release.yml`, which is the point: this failure shape was a red
  pull request all along, and only became a bad release because nothing looked for it before the
  tag. It is also cheaper and more specific than the packed install/bundle gate - it names the
  offending package and the peer it wants, where a bundle failure only reports the specifier that
  could not be resolved. Both are kept.

### Changed

- **`release.yml` verifies the packed npm package *before* publishing it.** The npm side now
  mirrors the NuGet side's long-standing ordering ("Verify packed NuGet packages restore cleanly"
  runs before "Push to GitHub Packages"): `verify-packed-npm-install.sh` grew a `packed` mode that
  installs the local `npm pack` tarball, and that runs between the pack and the publish steps. The
  post-publish run is kept as a `published` mode rather than dropped - it is not redundant, because
  the publish step rewrites the package before pushing it (renamed to `@dignite-projects/ng.site`,
  every `@dignite/*` dependency turned into an `npm:@dignite-projects/...@<range>` alias), and
  nothing before the publish can exercise that rewrite.

  This ordering is what `0.1.0-preview.10` was missing. It failed the bundle check and printed *"Do
  not publish this as the released version"* about a package that was **already** on GitHub
  Packages - pushed under the `latest` dist-tag, and, being the first version ever published under
  that package name, `latest` had no earlier release to roll back to. A verification that can only
  report on an artifact it can no longer stop is not a gate.
- **The duplicate-package check accepts bare package names, not just scopes**, and both workflows
  now pass `@dignite @abp ng-zorro-antd @angular/{core,common,forms,router,cdk}`. The failure mode
  is a property of the library (module-scoped `InjectionToken` identity), not of its name, so a
  scope-only target list could not express `ng-zorro-antd` - the one unscoped package here whose
  duplication is a live risk, per the range narrowing below. A target matching nothing installed now
  fails the run instead of passing vacuously, since a typo'd target is otherwise indistinguishable
  from a clean tree.

  `@angular/*` is enumerated rather than taken as a whole scope on purpose: those five are what the
  published package declares and what ships in a consumer's bundle, while the scope also holds build
  tooling (`@angular/build`, `@angular/cli`, `@angular/compiler-cli`, `@angular/language-service`)
  where a nested second copy is ordinary and harmless - targeting the scope would only teach people
  to ignore the check. `tslib` is deliberately out for the same reason: it is stateless inline
  helpers with no tokens and no identity, and it genuinely is installed twice here (2.8.1 at the
  root, 1.14.1 nested under `tsyringe`) with no consequence.
- Bumped `@dignite/ng.flex-fields`, its `-ckeditor` and `-file-explorer` adapters and
  `@dignite/ng.file-explorer` from `^10.0.0-rc.14` to `^10.0.0-rc.15`, in both the Host dev app and
  the published library, with `angular/package.json`'s `resolutions` block following as usual.
  This is the fix for the failure that stopped `0.1.0-preview.10`.

  What preview.10 actually did: its published package installed fine and type-checked fine, then
  failed the release workflow's bundle step with two `Could not resolve "@abp/ng.components/tree"`
  errors - one reached through `@dignite/ng.flex-fields`, one through `@dignite/ng.file-explorer`.
  Both packages import `@abp/ng.components/tree` from their emitted bundles while declaring
  `@abp/ng.components` as a `peerDependency`, and every ABP 10.5 + Angular 21 consumer installs with
  `--legacy-peer-deps` (`@abp/ng.theme.shared` pins `@swimlane/ngx-datatable@~22`, whose Angular peer
  range stops at 20), under which npm installs no peers at all. So the package was published with an
  import that resolves to nothing in a real consumer's tree. Neither `npm install` nor a
  `tsc --noEmit` over `provideSite()` can see it - ng-packagr's rolled-up `.d.ts` only exposes the
  opaque `EnvironmentProviders` return type, so TypeScript never loads the field types' declarations;
  only a bundler walking the real `.mjs` import graph does.

  `10.0.0-rc.15` moves `@abp/ng.components` to `dependencies` in both packages, so
  `--legacy-peer-deps` installs it. Verified here rather than assumed: `npm pack`ing this build and
  running `verify-packed-npm-install.sh packed` against the tarball installs and bundles cleanly,
  where the same command on the rc.14 tree reproduces preview.10's two unresolved specifiers exactly.
- Narrowed `ng-zorro-antd` in `angular/projects/site/package.json` from `^21.0.2` back to `~21.0.2`.
  The dependency reclassification in `8913ab1` widened it, and that range is a live hazard for
  consumers: `@abp/ng.components@10.5.0` depends on `ng-zorro-antd: ~21.0.0-next.1`, i.e. `< 21.1.0`.
  A consumer whose root resolves `^21.0.2` to 21.1+ gets a second copy nested under
  `@abp/ng.components` - and two copies are two module-scoped `NZ_CONFIG` tokens and two
  `NzConfigService` instances, so `provideNzConfig()` / `provideNzI18n()` configure one of them while
  components from the other side never see it.

  Not hypothetical: abp-modules' own two Angular workspaces currently sit at 21.3.3 at the root with
  21.0.2 nested underneath. This repository escaped it only because the workspace root
  (`angular/package.json`) has always pinned `~21.0.2` - which is exactly why the local duplicate
  check could never have caught this. The check reads *this* workspace's installed tree, and the risk
  lived entirely in the range the *published* package.json hands to someone else's installer.

### Fixed

- **`@angular/platform-browser` is now declared in `peerDependencies`** - the first thing the new
  peer-closure check found on the tree it was written against. `@angular/cdk`, `ng-zorro-antd` and
  `@ant-design/icons-angular` all require it as a non-optional peer and all three sit in
  `@dignite/ng.site`'s installed closure, yet the package named it in neither list. It belongs in
  `peerDependencies` rather than `dependencies` under this package's standing rule - a package is a
  peer only if a consumer is guaranteed to already have it, and any Angular application that
  bootstraps in a browser has `@angular/platform-browser` by construction. That guarantee was
  already implicit in `verify-packed-npm-install.sh`, whose scratch consumer has listed it as part
  of the ABP/Angular host baseline from the start; it just was never written down anywhere a
  consumer's own installer could read it.

## [0.1.0-preview.10] - 2026-09-05

### Added

- **`.github/workflows/ci.yml` - pull-request and main-branch verification.** Until now
  `release.yml` was the repository's only CI: nothing was built, tested or checked until someone
  pushed a version tag, so a failure was discovered on the release path with the tag already cut.
  The new workflow mirrors release.yml's verification steps and stops there - no packing, no
  publishing, no credentials. One deliberate difference from release.yml: it also runs
  `Dignite.Site.Mcp.Tests` (the standing MCP-tool/DTO contract test, which release.yml never ran,
  and which is what catches an MCP tool's parameters drifting from the DTO it builds). Both
  workflows install the Angular workspace with `yarn install --frozen-lockfile` and run the same
  duplicate-package and package-dependency checks; the release side's move off
  `npm install --no-package-lock` is recorded under Changed below.

  Its very first run failed in `Setup Node.js`, before a single `run:` step had executed, with
  *"Failed to replace env in config: ${GITHUB_TOKEN}"*. `angular/.npmrc` maps the
  `@dignite-projects` scope to GitHub Packages and names `${GITHUB_TOKEN}` there as a **literal**
  env-var placeholder; Yarn Classic substitutes every such placeholder in its resolved config on
  every invocation and throws when one is unset, and `actions/setup-node`'s `cache: yarn` input
  probes `yarn cache dir` - itself a yarn invocation, reading that file - before the job's own
  steps begin. Setting the token on the install step is therefore too late: it has to be a
  job-level `env:`, which release.yml already did for exactly this reason. Nothing in either
  workflow installs from that scope any more, so the token is never actually used - the variable
  only has to exist. This is the install-side twin of the `NODE_AUTH_TOKEN` placeholder problem
  recorded under Fixed below: the same eager substitution, reached through a different file.

  There is still no lint step, for the reason release.yml already documents (~14 pre-existing
  `ng lint site` violations).
- **`.github/scripts/check-angular-package-duplicates.mjs`, run by `ci.yml` and `release.yml`**:
  fails when one `@dignite/*` package is installed more than once in the tree. Angular libraries
  register through module-scoped `new InjectionToken(...)` values, so two copies are two distinct
  DI keys and a provider registered against one is invisible to a consumer of the other - the field
  type is simply absent at runtime, with nothing failing at install or build time. This is the
  check that would have caught the `@dignite/ng.flex-fields` split described under Changed below,
  and it is why both workflows install with Yarn rather than npm: npm dedupes the exact graph Yarn
  Classic splits, so the same check after `npm install` would pass vacuously.

### Changed

- **BREAKING**: the Angular library is renamed `@dignite/site` -> `@dignite/ng.site` (the
  pre-release GitHub Packages mirror follows: `@dignite-projects/site` -> `@dignite-projects/ng.site`),
  matching the `@dignite/ng.*` convention every other Dignite Angular package already uses.
  Consumers update the dependency name and every import path (`@dignite/site` and
  `@dignite/site/config` both move to their `ng.site` equivalents). Neither name has ever been
  published to npmjs - only pre-release builds went out under the old name to GitHub Packages - so
  no stable version is orphaned by the rename.
- Reclassified `angular/projects/site/package.json`'s dependencies against a single rule: a
  package only belongs in `peerDependencies` if a consumer is guaranteed to already have it -
  everything else is a `dependency`. The reason this matters in practice: every ABP 10.5 +
  Angular 21 host installs with `--legacy-peer-deps` (`@abp/ng.theme.shared` pins
  `@swimlane/ngx-datatable@~22`, whose own Angular peer range stops at 20), and npm does not
  install peers at all under that flag - Yarn Classic never installed them either. A peer the
  host doesn't already carry is therefore not a documented extra install step, it's an
  unresolvable import the consumer only discovers at their own build. Concretely: `@angular/cdk`
  and `ng-zorro-antd` stay `dependencies` (they arrive via `@abp/ng.components`, which not every
  ABP host has, so a consumer needs this package to bring its own copy); `@swimlane/ngx-datatable`
  moves dependency -> peer (guaranteed by `@abp/ng.theme.shared`).
- Bumped `@dignite/ng.flex-fields`, `-ckeditor` and `-file-explorer` from `^10.0.0-rc.5` to
  `^10.0.0-rc.14`, and dropped `@ckeditor/ckeditor5-angular`, `ckeditor5`, `marked` and
  `@dignite/ng.file-explorer` from this package entirely. Those four were only ever here to work
  around the adapters declaring them as `peerDependencies`, which `--legacy-peer-deps` never
  installs; flex-fields `10.0.0-rc.13` declares them as its own adapters' `dependencies`, so they
  now arrive transitively. Raising the floor is part of the fix, not housekeeping - a consumer
  resolving to `rc.5` under the old `^10.0.0-rc.5` range would get neither the adapters'
  declarations nor this package's, i.e. exactly the four unresolvable imports this whole
  reclassification exists to prevent.
- The four `@dignite/*` packages the Host dev app pulled through the GitHub Packages alias
  (`npm:@dignite-projects/...@10.0.0-rc.5`) are now plain public npmjs dependencies at
  `^10.0.0-rc.14`; all four reached npmjs for the first time at `rc.11`/`rc.13`.
  `angular/.npmrc`'s GitHub Packages auth is now only needed to *publish* this repo's own
  pre-release package, not to install anything. The release workflow's scope-swap step is
  unaffected - `@dignite-projects/*` still mirrors every version on GitHub Packages.
- Pinned `@dignite/ng.flex-fields` and `@dignite/ng.file-explorer` to `10.0.0-rc.14` through a
  `resolutions` block in `angular/package.json`. Through `10.0.0-rc.13` the adapter packages
  declared their siblings at `^10.0.0-rc.4`, while npmjs' `latest` dist-tag for those siblings
  pointed at `10.0.0-rc.11` (`rc.13` shipped under `next`). Yarn Classic - which this workspace uses -
  prefers the `latest`-tagged version for any range that admits it, so a plain install produced two
  copies: `rc.13` at the root for this library, `rc.11` nested under `@dignite/ng.flex-fields-ckeditor`
  and `-file-explorer` for the field types they register. That is not a wasted-bytes problem:
  `FLEX_FIELD_TYPES` is a module-scoped `new InjectionToken(...)`, so two copies are two distinct DI
  keys - `provideCKEditorFieldType()` would register into a token `FieldTypeResolver` never reads,
  and the content editor would throw at runtime exactly as if the field type had never been
  provided. npm dedupes the same graph to a single copy and is unaffected, which is also why the
  release workflow's npm-based `verify-packed-npm-install.sh` cannot catch it.
  `10.0.0-rc.14` fixes the upstream half: the adapters now declare their siblings at the version
  being released, and a Yarn Classic install of `rc.14` here resolves to exactly one copy of each
  package with the block removed. It is kept anyway because only one of the two halves is gone -
  abp-modules still publishes pre-releases under `next` alone, so `latest` keeps lagging and any
  future range wide enough to admit an older sibling resolves backwards again. The block costs a
  version bump per upgrade and makes the single-copy guarantee independent of a dist-tag this
  repository does not control; `check-angular-package-duplicates.mjs` is what says when it has
  become redundant rather than load-bearing.
- **`release.yml` installs the Angular workspace with `yarn install --frozen-lockfile`** instead of
  `npm install --no-package-lock`, so the released artifact is built from the tree the committed
  lockfile describes - the same one `ci.yml` verifies and every developer installs. npm also does
  not honour Yarn's `resolutions`, so under npm the release resolved the duplicate-copy question
  independently of the pin meant to settle it. The duplicate-package check now runs on the release
  path too, which it could not usefully do under npm (npm dedupes what Yarn Classic splits).
  `--legacy-peer-deps` goes away with npm: Yarn Classic does not enforce peer ranges, which is all
  that flag was working around.
- **`registry-url` moves off the job's first `actions/setup-node` onto a second call placed after
  the last yarn command**, which is what makes the switch above safe. setup-node writes an
  `//registry.npmjs.org/:_authToken=${NODE_AUTH_TOKEN}` placeholder into a generated `.npmrc` that
  stays active for every later step in the job; Yarn Classic eagerly substitutes every env-var
  placeholder in its resolved config on every invocation, not just registry-touching ones, and
  throws when one is unset - and nothing sets `NODE_AUTH_TOKEN` until the npmjs publish step at the
  very end. The second call still runs before both publish steps, because it is what writes the
  `$NPM_CONFIG_USERCONFIG` they depend on, and deliberately omits `cache: yarn` (that input makes
  setup-node probe `yarn cache dir`, itself a yarn invocation). abp-modules hit the identical
  failure and fixed it the same way.
- **`yarn test` runs `ng test site` instead of `ng test Host`.** The Host app has no spec files at
  all, so the script failed outright with "No tests found matching the following patterns"; the
  library's 29 tests were only reachable by typing `ng test site`, which `release.yml` already ran
  but no documented local command did.

### Removed

- `ContentEditorComponent`'s global `::ng-deep :root` block remapping CKEditor 5's
  `--ck-color-base-*` tokens onto the host theme. `@dignite/ng.flex-fields-ckeditor`
  `10.0.0-rc.13` ships that bridge itself, with a longer fallback chain than this copy had (a
  LeptonX token -> the Bootstrap 5.3 token every ABP Angular theme defines -> CKEditor's own stock
  literal, so a non-ABP host sees no change at all) and two fixes this copy never had:
  `.ck-editor__editable_inline`'s fully transparent border/background, which left an empty
  Basic-mode field indistinguishable from blank space, and `--ck-content-font-color`. Upstream also
  maps the editor surface to `--lpx-card-bg` where this copy used `--lpx-content-bg` for both
  background *and* foreground, flattening the toolbar/canvas distinction CKEditor's own stock
  palette makes. Keeping a copy here would not have added anything and would have fought the
  upstream rule at equal `:root` specificity, decided by style injection order alone.

### Fixed

- **The pre-release npm publish would have failed on its dist-tag, and a failure would have been
  reported as success either way.** Two defects in the same step, neither of which any run has
  surfaced yet because `release.yml` has not been tagged since.

  npm/cli now refuses to publish a version carrying a SemVer pre-release suffix when its dist-tag
  is left at the default — *"You must specify a tag using --tag when publishing a prerelease
  version"* — and the check is on whether `--tag` was passed at all, not on what it was set to.
  Every version this step publishes is a pre-release, so the next tagged run would have stopped
  here, after the NuGet packages had already been pushed. That is not hypothetical: it is exactly
  how `v0.5.0-preview.3` failed in dignite-projects/vault-extract, leaving that version published
  on one channel only. `--tag latest` is now passed explicitly, rather than reusing
  `steps.channel.outputs.npm-tag` (`next` on this branch): GitHub Packages only ever receives
  pre-releases here — stable goes to npmjs under the public `@dignite/*` name — so `latest`
  tracking the newest preview is what a consumer of this channel wants, it keeps an unpinned
  install resolving, and it stops the `latest` tag earlier untagged publishes already set from
  freezing on a stale preview.

  The second defect is why the first would have been confusing to diagnose: the publish ran as
  `if ! npm publish … | tee /tmp/npm-publish.log`, and the step shell is `bash -e` with no
  `pipefail`, so the pipeline's status was always `tee`'s — zero. The `if !` branch could never
  fire, the "already published" soft-skip was unreachable, and a real failure (an `E401`, or this
  `--tag` error) would have been reported as a green step. The publish now redirects to the log
  and tests `npm`'s own exit status, which is also what makes `exit 1` an `exit $status`. The same
  bug, and the same fix, as dignite-projects/vault-extract's release workflow.

- **`dotnet restore Dignite.Site.slnx` failed with `NU1605`**, so the new CI workflow and the next
  tagged release alike would have stopped at their first .NET step.
  `Microsoft.Extensions.FileProviders.Embedded` was pinned at `10.0.9` by `Dignite.Site.Host`,
  `Dignite.Site.Domain.Shared` and `Dignite.Site.Public.Web`, while abp-modules raised its own
  centrally-managed version to `10.0.11`. Two projects here reach that package through a relative
  `ProjectReference` into abp-modules - Host via `Dignite.Abp.FlexFields.CKEditor`, Public.Web via
  `Dignite.Abp.FlexFields.Abstractions` - so the resolved graph became a downgrade, which
  `NU1605`-as-error rejects. All three pins move to `10.0.11`.

  Nothing noticed sooner because there was no CI and `release.yml` has not run since abp-modules
  made that change. Both workflows check out abp-modules' *default branch*, so this class of drift
  arrives with no commit on this side at all - the first CI run on a pull request that changed
  nothing in `src/` found it.
- The library declared `@abp/ng.oauth`, `@abp/ng.components`, and `@volo/abp.commercial.ng.ui` as
  `dependencies` without importing any of them anywhere in the source or the built bundle -
  `@volo/abp.commercial.ng.ui` in particular was forcing a commercial package onto every consumer
  for no reason. Conversely, the built bundle imports `@angular/common`, `@angular/core`,
  `@angular/forms`, `@angular/router`, `rxjs`, and `@ngx-validate/core` (the last one only shows up
  in the compiled output, not the TS source - Angular's partial compilation flattens
  `ThemeSharedModule`'s re-export straight to the directive's home package) without declaring any
  of them. All are now declared - the Angular/rxjs set and `@ngx-validate/core` as
  `peerDependencies`, matching the reclassification above. A new step in both workflows
  (`check-angular-package-deps.mjs`, ported from `abp-modules`) now fails the build if a future
  emitted import and `package.json` drift apart again, rather than waiting for a consumer to hit
  it first.
- **The field-picker and page-parent-picker dropdown panels stayed white in a dark host.** Both
  painted their panel with `var(--lpx-content-bg, #fff)`, but `--lpx-content-bg` is a **full**
  LeptonX token (`@volosoft/ngx-lepton-x`: `#f0f4f7` light, `#121212` dark). LeptonX **Lite** —
  `@volo/ngx-lepton-x.lite`, which `@abp/ng.theme.lepton-x` wraps and which this app actually runs —
  never defines it: it ships 11 `--lpx-*` tokens and this is not one of them. The chain fell straight
  through to the literal `#fff`, so the panels stayed white in every theme while their own items kept
  following `--bs-body-color` into light-grey-on-white. Both now fall back to `--bs-secondary-bg`
  first (`#e9ecef` light, `#343a40` dark in Lite), the Bootstrap 5.3 “one step off the body surface”
  token that every Bootstrap-based theme defines at `:root` and redefines under `[data-bs-theme=dark]`.
  Light mode moves from pure white to `#e9ecef`. The same fix landed in `@dignite/ng.flex-fields`’
  `Select` and `Tree` controls, which carried an identical chain.
- **The field picker's multi-select tags were near-illegible in a dark host.** The picker runs
  `nzMode="multiple"`, and ng-zorro hardcodes the tag's entire chrome — `background: #f5f5f5`,
  `border: 1px solid #f0f0f0`, `rgba(0, 0, 0, 0.45)` on the remove icon — while the label does follow
  the host, because the block already sets `color: inherit`. Dark mode therefore showed a light label
  on a near-white chip with an invisible “×”. Mapped onto `--bs-secondary-bg`, `--bs-border-color` and
  `--bs-secondary-color`. The same fix landed in `@dignite/ng.flex-fields`’ `Select` control.
- **A selected option in the field picker's dropdown rendered white text on the panel background once
  the mouse left it.** The rule meant to give selected options a `--lpx-brand` fill carried
  `!important` on its colour but not on its background, while the `.ant-select-item` rule below it
  zeroes every option background with `!important` — and `!important` beats specificity, so the
  background never applied and the white text always did. Invisible while the panel was `#fff`,
  merely illegible once it started following `--bs-secondary-bg`. Selected options now take no colour
  of their own and read exactly like unselected ones, with ant-design's own checkmark as the
  indicator; the picker is `nzMode="multiple"`, so several rows are selected at once and filling each
  of them competes with the hover state rather than adding information. The same fix landed in
  `@dignite/ng.flex-fields`' `Select` control, which carried an identical copy.
- **`AngularInstallationInfo.json` told consumers to install `@dignite/ng.flex-fields` in a way that
  no longer exists.** Its note read "Not published to npm. Consumed as a `file:` dependency pointing
  at the sibling repo's built output; requires `preserveSymlinks`..." - written before the package
  reached public npmjs at `rc.11`/`rc.13`, since when it has been an ordinary registry dependency
  that arrives transitively with `@dignite/ng.site`. The `preserveSymlinks` half was never true of
  this package either: `angular/scripts/symlink-config.ps1` lists no `@dignite` scope at all and its
  `$PackageDirectories` is empty, so the setting in `angular.json` and `tsconfig.prod.json` is
  inherited ABP-template configuration serving a different workflow. Replaced with what a consumer
  actually needs to know - that it arrives with the library, and that it has to resolve to exactly
  one copy, for the `FLEX_FIELD_TYPES` reason documented under Changed above.
- **The content editor's slug preview showed an address the server would not serve.**
  `ContentEditorComponent`'s `slugPreview` mirrored only the page's route template, so switching a
  content's language left the previewed address unchanged - while `SiteUrlContext.ApplyCulturePrefix`
  on the server prefixes every non-default-language content's path with `/cultureName`. Preview and
  served address therefore disagreed for every content not in the site's default language, and the
  disagreement was invisible to anyone working only in the default language, where both are
  unprefixed. The component now carries the schema's `defaultLanguage` (falling back to the first
  enabled language) and applies the same rule through a private `applyCulturePrefix()` hung off
  `slugPreview`: nothing for the default language, `/{cultureName}` in front of everything else,
  with the site root special-cased so `/` becomes `/{cultureName}` and not `//{cultureName}`. A
  plain equality check against `defaultLanguage` is enough here, where the server normalizes through
  `CultureNameNormalizer` first, because the value compared is always one of the schema's own
  enabled languages.

## [0.1.0-preview.9] - 2026-08-30

### Added

- `Dignite.Site.Host` seeds a small demo site on first run (`SiteContentDataSeedContributor`):
  Home, About, an Events page demonstrating an optional `{slug?}` route placeholder, a
  parent/child News section demonstrating a regex-constrained route placeholder, and a bilingual
  Contact page exercising the Seo preset field - idempotent by name/slug lookup, so it never
  touches an already-populated database.
- A standing MCP-tool/DTO contract test (`Dignite.Site.Mcp.Tests`) fails, with a specific
  message, whenever an MCP tool's parameters drift from the `Create`/`Update`/`List` DTO it
  builds - found by this exact class of drift letting `create_page`/`update_page` silently drop
  `template`/`contentTemplate` since those parameters were added.

### Changed

- `Page.Template` and `Page.ContentTemplate` are collapsed into one required `Template` field,
  used for both the page-list and content-detail render paths (the view itself already branched
  on `Model.Content`). A blank or misconfigured `Template` now throws the standard view-not-found
  error instead of silently falling back to `Default`. A migration backfills existing rows from
  whichever of the two columns was set before dropping `ContentTemplate` and tightening `Template`
  to `NOT NULL`.
- Tenant-scoped views now resolve from `/Tenants/{id}/...` instead of `/Site/{id}/...`
  (`TenantViewLocationExpander`), and a `Template` value may include a trailing `.cshtml` without
  breaking view resolution.

### Fixed

- The slug preview's placeholder scanner used a regex that could not tell a `{name:FORMAT}`
  token's own closing brace apart from a balanced one inside its `:REGEX` segment (e.g. `\d{4}`),
  truncating the preview mid-regex and leaking the remainder as literal text. Ported the server's
  brace-depth-aware scan.
- Two page routes that reduce to the same bare address (e.g. a non-slug month-index page and a
  regex-constrained, slug-bearing sibling both resolving to `/news`) resolved unpredictably,
  picking whichever candidate an ordinal text sort happened to try first. A route with no
  `{slug}` now wins as the more complete address, the same reasoning that already prefers a
  literal route over a template sharing its address, extended one level.

## [0.1.0-preview.8] - 2026-08-26

### Fixed

- Collapsing a Matrix block used `*ngIf` to hide its sub-field controls, which destroys them - and
  the shared `FieldTypeControlBase.ngOnDestroy()` removes a destroyed control from its parent
  `FormGroup`, wiping whatever was typed before Save ever ran. Table has no collapse feature and was
  unaffected. Switched to a CSS-based hide so the controls stay mounted (and registered) regardless
  of expand state.

- Save correctly disabled when a field's value violated its own required/min/max/maxlength rules,
  but nothing near the field said why - true for every flex field control, not just Table's numeric
  columns, since none of them render error text regardless of nesting depth. Each field now reads
  its own `FormControl` errors directly instead of depending on `ff-flex-field-control`'s mounted
  component to render them, since those leaf components live in the separately-published
  `@dignite/ng.flex-fields` package.

- `Seo`/`Matrix`/`Table` validate a value case-insensitively, so a client that writes a key in the
  wrong casing (e.g. an AI/MCP caller inferring `MetaTitle` from the C# source instead of the
  `metaTitle` wire convention) passed validation, but `ContentManager.SetFieldValuesAsync` then
  persisted whatever casing arrived byte-for-byte - silently unreadable to every downstream reader
  that expects camelCase, despite having saved without error. A new `INormalizesValue` re-derives
  the canonical camelCase shape before the value reaches the bag; an unparseable value is left
  untouched so `Validate`'s own error path is unaffected. Companion fix: Seo's four value keys are
  fixed by the C# type rather than admin-configured like Matrix's block types or Table's columns, so
  they had no way to appear in a field's own Configuration for an AI client to read -
  `IHasValueShape` now exposes them as a type-level fact through `list_field_types`/`FieldTypeDto`.

### Changed

- Matrix blocks now show a visible border; Table's "add row" control moved into the header, next to
  the per-row remove buttons.

## [0.1.0-preview.7] - 2026-08-18

### Fixed

- `SiteRenderController` set the resolved content culture on `CultureInfo.CurrentCulture` inside the
  async action method, but `CurrentCulture` is `AsyncLocal`-backed and an async method restores its
  caller's `ExecutionContext` on completion - the assignment never reached the view. Pages rendered
  with whatever culture `UseAbpRequestLocalization()` picked from the admin cookie / Accept-Language
  header instead of the culture in the URL. Now applied by a `CultureScopedViewResult` wrapper that
  sets the culture inside `ExecuteResultAsync`, the same async flow that actually renders the view,
  layout, partials, and tag helpers.

- `pages.component.ts`'s parent-page tree picker dropdown was still unthemed after `0.1.0-preview.6`:
  `nz-tree-select` concatenates its dropdown class into the same class string as `ant-select-dropdown`
  on one `<div>`, unlike `nz-select`, which puts it on the ancestor `.cdk-overlay-pane`. The existing
  rule, `.parent-picker-dropdown .ant-select-dropdown`, was a descendant selector asking for two
  classes that are actually on the same element, so it never matched. Corrected to the compound
  selector `.parent-picker-dropdown.ant-select-dropdown`.

- The CKEditor chrome dark-mode remap lived in `angular/src/styles.scss`, this repo's own local
  dev/test shell, which is never part of the published `@dignite/site` package and so had no effect
  on a real consuming host. Moved into `content-editor.component.ts` (which does ship with the
  library) as a global `::ng-deep :root` rule.

### Added

- The default content template (`Default.cshtml`) now shows the content's publish time below the
  page title.

## [0.1.0-preview.6] - 2026-08-17

### Fixed

- `@dignite/site`'s own components (`pages`, `fields`, `content-types/field-arrangement`) import
  `ng-zorro-antd/tree`, `ng-zorro-antd/tree-select`, `ng-zorro-antd/select`, and
  `ng-zorro-antd/auto-complete` directly, and `@dignite/ng.flex-fields` imports `ng-zorro-antd/tree`
  and `ng-zorro-antd/select` too - but `ng-zorro-antd` itself was never declared anywhere in
  `angular/projects/site/package.json`. It happened to resolve anyway because `@abp/ng.components`
  and `@dignite/ng.flex-fields` both depend on it directly, so it was always present transitively;
  the moment either of those stopped declaring it, consumers would get a bare module-not-found
  error with no obvious link back to this package. Now declared as a direct `dependency`, at the
  same `~21.0.2` floor as the workspace's own `angular/package.json`.

### Added

- `angular/projects/site/README.md` now documents the four `ng-zorro-antd` component stylesheets
  (`tree`, `tree-select`, `select`, `auto-complete`) every host must register as global styles -
  `nz-tree`/`nz-tree-select`/`nz-select`/`nz-autocomplete` render their dropdown/panel content
  through Angular CDK's overlay, outside this library's view tree, so they can only be styled
  globally, and no Angular library can wire that into a consuming app's `angular.json` on its
  behalf. `Dignite.Site.Host` and Dignite.Cloud had each independently rediscovered and hand-added
  the same four entries; the README now spells out the exact `angular.json` snippet, plus a command
  to re-derive the list if either package's `ng-zorro-antd` usage changes.

## [0.1.0-preview.5] - 2026-08-17

### Fixed

- `angular/projects/site/config/src/providers/route.provider.ts` (the `@dignite/site/config`
  entry point) imports `provideCKEditorFieldType` from `@dignite/ng.flex-fields-ckeditor` and
  `provideFileExplorerFieldType` from `@dignite/ng.flex-fields-file-explorer` - both called
  unconditionally by `provideSite()` - but `angular/projects/site/package.json` only declared
  `@dignite/ng.flex-fields`. Any consumer that only installed `@dignite/site` and called
  `provideSite()` per the docs got a module-not-found error the moment a bundler resolved the
  compiled `dignite-site-config.mjs`'s real imports - confirmed while integrating this package
  into Dignite.Cloud. Both packages are now declared as direct `dependencies`, at the same
  `^10.0.0-rc.5` floor as `@dignite/ng.flex-fields`.

### Added

- `angular/projects/site/README.md` now documents the four peer dependencies these two packages
  require but don't install for you - `@ckeditor/ckeditor5-angular`, `ckeditor5`, `marked` (for
  the CKEditor field type) and `@dignite/ng.file-explorer` (for the File Explorer field type).
  Deliberately kept as `peerDependencies`, not bundled, so a consumer whose content types never
  use rich-text or file-explorer fields isn't forced to install CKEditor's sizeable bundle;
  skipping one of them surfaces as a module-not-found error rather than an `npm install` failure,
  so the README spells out the full list instead of leaving it to be reconstructed one
  `peerDependencies` field at a time, the way it was for the Dignite.Cloud integration.
- A GitHub Packages install verification gate (`.github/scripts/verify-packed-npm-install.sh`),
  the npm equivalent of the NuGet restore gate added in `0.1.0-preview.3`: after publishing,
  installs the just-published `@dignite-projects/site` in an isolated scratch project - exactly as
  a real consumer would, aliased as `@dignite/site` with its documented peers - then bundles a
  file that imports `provideSite`. `npm install` alone would not have caught this release's bug:
  the missing dependencies only broke a bundler actually resolving the compiled `.mjs`'s import
  graph, not `npm install` or a `tsc --noEmit` type-check (`provideSite()`'s rolled-up `.d.ts`
  only exposes the opaque `EnvironmentProviders` return type, so TypeScript never had a reason to
  load the field types' own declarations).

## [0.1.0-preview.4] - 2026-08-17

### Fixed

- All four `*.HttpApi.Client` modules (`Dignite.Site.Admin`, `.Common`, `.Public`, and the unified
  `Dignite.Site`) called `AddHttpClientProxies` - dynamic proxies, which resolve each method by
  fetching `/api/abp/api-definition` from the configured `BaseUrl` at call time. Behind an API
  gateway, a downstream service's `BaseUrl` is the gateway itself, and the gateway's
  `/api/abp/api-definition` aggregates a *different* service's action list (confirmed against
  Dignite.Cloud: the gateway's definition document had zero `site-public` entries). Every call
  through the gateway failed with `Volo.Abp.AbpException: Could not find remote action for method:
  ...`, forcing downstream services to point `BaseUrl` at Site directly and bypass the gateway.
  Switched all four modules to `AddStaticHttpClientProxies`, which uses the `ClientProxies/*.cs` /
  `*.Generated.cs` classes `abp generate-proxy` already produces for Admin and Public (`dotnet pack`
  included them in every prior release, but nothing ever registered them) - their routes are baked in
  at generation time, so no live api-definition lookup is needed.

### Added

- `Dignite.Site.Public.HttpApi.Client.Tests`: `StaticClientProxyRegistrationTests` resolves an app
  service by interface from the client-side container and asserts the concrete type is the generated
  `*ClientProxy`, not a Castle dynamic proxy - a regression back to `AddHttpClientProxies` now fails
  this test instead of only surfacing behind a gateway in production. `ClientProxyCoverageTests`
  asserts, for each of the four modules, that its `Application.Contracts` assembly's app service
  interfaces exactly match the interfaces its `HttpApi.Client` assembly has a generated proxy for -
  static registration silently drops any app service that is missing one.

## [0.1.0-preview.3] - 2026-08-17

### Fixed

- `angular/projects/site/package.json` still declared `"@dignite/ng.flex-fields": "^10.0.0-rc.4"`,
  even though flex-fields `rc.5` renamed its field-type registration keys (`TextEdit`→`Text`,
  `NumericEdit`→`Number`, `DateEdit`→`DateTime`, `Switch`→`Boolean`, `TreeView`→`Tree`) and this
  package's own code was already updated for that rename. The declared floor now reads
  `^10.0.0-rc.5`, so this package can no longer be installed alongside a `flex-fields` version whose
  field types it doesn't actually understand.

### Added

- A NuGet restore verification gate in the release workflow (`release.yml`): after packing, every
  produced `.nupkg` is restored in an isolated scratch project against this run's own `artifacts/`
  output, GitHub Packages, and nuget.org, before anything is pushed. `0.1.0-preview.2` shipped a
  NuGet dependency pinned to `Dignite.FileExplorer.Application.Contracts >= 10.0.0-rc.6` - a version
  that was never published, because abp-modules' workspace `<Version>` had already been bumped past
  its last release at pack time. `dotnet restore Dignite.Site.slnx` never caught this: Site's own
  build resolves that dependency through a `ProjectReference`, not the `PackageReference` a real
  consumer gets from the packed output. This gate restores what a consumer would actually install.

## [0.1.0-preview.2] - 2026-08-17

### Added

- HTTP controllers for the three SEO document app services - `RobotsDocumentPublicController`,
  `SitemapDocumentPublicController`, `FeedDocumentPublicController` - under `api/site-public/robots`,
  `api/site-public/sitemap` and `api/site-public/feed`, plus their generated
  `Dignite.Site.Public.HttpApi.Client` proxies. `IRobotsDocumentAppService`, `ISitemapDocumentAppService`
  and `IFeedDocumentAppService` were previously only called in-process from `Dignite.Site.Public.Web`; a
  deployment that runs the Application layer as a separate service now has an HTTP surface to reach them
  through.

### Fixed

- The pre-release GitHub Packages publish step now rewrites every `@dignite/*` dependency in the
  packed Angular library's `package.json` to the `npm:@dignite-projects/*` alias form, alongside
  the existing package `name` rewrite. `@dignite-projects/site@0.1.0-preview.1` still declared a
  dependency on `@dignite/ng.flex-fields` - the public npmjs name, which doesn't exist there
  pre-release (only `@dignite-projects/ng.flex-fields` on GitHub Packages does) - so `npm install`
  of that version 404'd on it. The stable/npmjs publish path is unaffected.

## [0.1.0-preview.1] - 2026-08-16

First preview release. Introduces the NuGet packaging pipeline for Dignite.Site: `src/`'s Domain,
Application, HttpApi (and their Admin / Common / Public sub-app slices), EntityFrameworkCore,
MongoDB, Mcp, and Installer projects are now packable and publish to GitHub Packages, so
downstream services can consume them via `PackageReference` instead of a cross-repository
`ProjectReference`. As a `0.y.z` pre-release the package surface may still change.

### Added

- NuGet packaging infrastructure: versioned `common.props`, a release GitHub Actions workflow, and
  this changelog.

[Unreleased]: https://github.com/dignite-projects/site/compare/v3.1.1...HEAD
[3.1.1]: https://github.com/dignite-projects/site/compare/v3.1.0...v3.1.1
[3.1.0]: https://github.com/dignite-projects/site/compare/v3.0.1...v3.1.0
[3.0.1]: https://github.com/dignite-projects/site/compare/v3.0.0...v3.0.1
[3.0.0]: https://github.com/dignite-projects/site/compare/v2.3.0...v3.0.0
[2.3.0]: https://github.com/dignite-projects/site/compare/v2.2.0...v2.3.0
[2.2.0]: https://github.com/dignite-projects/site/compare/v2.1.0...v2.2.0
[2.1.0]: https://github.com/dignite-projects/site/compare/v2.0.0...v2.1.0
[2.0.0]: https://github.com/dignite-projects/site/compare/v1.0.1...v2.0.0
[1.0.1]: https://github.com/dignite-projects/site/compare/v1.0.0...v1.0.1
[1.0.0]: https://github.com/dignite-projects/site/releases/tag/v1.0.0
