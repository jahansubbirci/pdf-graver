using Caliburn.Micro;
using pdf_graver.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Threading;

namespace pdf_graver
{
    public class AppBootstrapper : BootstrapperBase
    {

        SimpleContainer container;
        public AppBootstrapper()
        {
            Initialize();

        }



        protected override void Configure()
        {
            container = new SimpleContainer();
            container.Instance(container);

            // Core Caliburn.Micro services
            container
                .Singleton<IWindowManager, WindowManager>()
                .Singleton<IEventAggregator, EventAggregator>();

            // Automatically register all ViewModels in the current assembly
            var viewModelTypes = GetType().Assembly.GetTypes()
                .Where(type => type.IsClass && type.Name.EndsWith("ViewModel"));

            foreach (var viewModelType in viewModelTypes)
            {
                container.RegisterPerRequest(viewModelType, null, viewModelType);
            }
        }




        protected override void OnExit(object sender, EventArgs e)
        {
            base.OnExit(sender, e);
        }

       

        protected override void OnUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
        {
            base.OnUnhandledException(sender, e);
        }
        protected override object GetInstance(Type service, string key)
        {
            return container.GetInstance(service, key);
        }

        protected override IEnumerable<object> GetAllInstances(Type service)
        {
            return container.GetAllInstances(service);
        }

        protected override void BuildUp(object instance)
        {
            container.BuildUp(instance);
        }

        protected override void OnStartup(object sender, StartupEventArgs e)
        {
            DisplayRootViewForAsync<HomeViewModel>();
        }

        protected override IEnumerable<Assembly> SelectAssemblies()
        {
            return new[] { Assembly.GetExecutingAssembly() };
        }
    }
}
