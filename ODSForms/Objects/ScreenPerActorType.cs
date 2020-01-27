using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ODSForms.Objects
{
    public static class ScreenPerActorType
    {
        private static Dictionary<string, List<int>> _actor_screens = new Dictionary<string, List<int>>();
        static ScreenPerActorType ()
        { 
            
            _actor_screens.Add("Producer",
                new List<int> { Constants.cteScreen3, Constants.cteScreen4, Constants.cteScreen5, Constants.cteScreen6, Constants.cteScreen8, Constants.cteScreen9, Constants.cteScreen10, Constants.cteScreenFinish
            });


            _actor_screens.Add(
                "Importer", new List<int> { Constants.cteScreen6, Constants.cteScreen7, Constants.cteScreen8, Constants.cteScreen10, Constants.cteScreenFinish });
            _actor_screens.Add(
                "Exporter", new List<int> { Constants.cteScreen6, Constants.cteScreen8, Constants.cteScreen10, Constants.cteScreen11, Constants.cteScreenFinish });
            _actor_screens.Add(
                "Destroyer", new List<int> { Constants.cteScreen6, Constants.cteScreen8, Constants.cteScreen10, Constants.cteScreen14, Constants.cteScreenFinish });

            _actor_screens.Add(
                "PAU", new List<int> { Constants.cteScreen6, Constants.cteScreen8, Constants.cteScreen10, Constants.cteScreen12, Constants.cteScreenFinish });
            _actor_screens.Add(
                "FDST", new List<int> { Constants.cteScreen6, Constants.cteScreen8, Constants.cteScreen10, Constants.cteScreen12, Constants.cteScreenFinish }
                );
        }
     
        public static List<int> GetActiveScreens (bool? producer, bool? importer, bool? exporter, bool? destroyer, bool? pau, bool? fdst )
        {

            var _screenList = new List<int>();
            if (producer.GetValueOrDefault()) _screenList.AddRange(_actor_screens["Producer"] );
            if (importer.GetValueOrDefault())
            {
                _screenList.AddRange(
                    from sc in _actor_screens["Importer"]
                    where !_screenList.Contains(sc)
                    select sc
                );
            }

            if (importer.GetValueOrDefault())
            {
                _screenList.AddRange(
                    from sc in _actor_screens["Importer"]
                    where !_screenList.Contains(sc)
                    select sc
                );
            }


            if (exporter.GetValueOrDefault())
            {
                _screenList.AddRange(
                    from sc in _actor_screens["Exporter"]
                    where !_screenList.Contains(sc)
                    select sc
                );
            }

            if (destroyer.GetValueOrDefault())
            {
                _screenList.AddRange(
                    from sc in _actor_screens["Destroyer"]
                    where !_screenList.Contains(sc)
                    select sc
                );
            }

            if (pau.GetValueOrDefault())
            {
                _screenList.AddRange(
                    from sc in _actor_screens["PAU"]
                    where !_screenList.Contains(sc)
                    select sc
                );
            }

            if (fdst.GetValueOrDefault())
            {
                _screenList.AddRange(
                    from sc in _actor_screens["FDST"]
                    where !_screenList.Contains(sc)
                    select sc
                );
            }
            return _screenList;
        }

    }
}