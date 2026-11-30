using Kentico.Xperience.Admin.Base;
using Kentico.Xperience.Labs.ContentItemVersionCompare.Admin;

[assembly: CMS.RegisterModule(typeof(ContentItemVersionCompareAdminModule))]

// Adds a new application category
[assembly: UICategory(ContentItemVersionCompareAdminModule.CUSTOM_CATEGORY, "Content Item Version Compare", Icons.CustomElement, 100)]

namespace Kentico.Xperience.Labs.ContentItemVersionCompare.Admin;

internal class ContentItemVersionCompareAdminModule : AdminModule
{
    public const string CUSTOM_CATEGORY = "Kentico.Xperience.Labs.ContentItemVersionCompare.Admin.Category";

    public ContentItemVersionCompareAdminModule()
        : base("Kentico.Xperience.Labs.ContentItemVersionCompare.Admin")
    {
    }

    protected override void OnInit()
    {
        base.OnInit();

        // Makes the module accessible to the admin UI
        // Must match AdminOrgName/ProjectName in the .csproj and orgName/projectName in Client/webpack.config.js
        RegisterClientModule("kentico", "xperience-labs-content-item-version-compare-admin");
    }
}
