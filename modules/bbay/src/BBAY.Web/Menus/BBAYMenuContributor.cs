using System.Threading.Tasks;
using Volo.Abp.UI.Navigation;

namespace BBAY.Web.Menus;

public class BBAYMenuContributor : IMenuContributor
{
    public async Task ConfigureMenuAsync(MenuConfigurationContext context)
    {
        if (context.Menu.Name == StandardMenus.Main)
        {
            await ConfigureMainMenuAsync(context);
        }
    }

    private Task ConfigureMainMenuAsync(MenuConfigurationContext context)
    {
        //Add main menu items.
        context.Menu.AddItem(new ApplicationMenuItem(BBAYMenus.Prefix, displayName: "BBAY", "~/BBAY", icon: "fa fa-globe"));

        return Task.CompletedTask;
    }
}
