using System;

namespace Intraverse.EventModule.Common
{
    public static class EventModuleController
    {
        private static IInternalEventController controller;

        public static IEventController Controller => controller;

        public static void SetController(IInternalEventController eventController)
        {
            if (controller != null && eventController != null)
            {
                throw new InvalidOperationException("EventModuleController has already been set.");
            }

            controller = eventController;
        }
    }
}
