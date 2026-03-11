using DigitalTwinMaker.UI;
using inetum.unityUtils;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace DigitalTwinMaker.PopUp
{
    public static class FactoryUrl
    {
        private const string factoryUrlKey = "factoryURLsKey"; //key factoryUrlKey was use in previous version and cause issue when retrograding
        private const string factoryUrlSelectedKey = "factoryURlsSelectedKey";
        private const string factoryUrlNameKey = "factoryUrlNameKey";

        public static (List<string> names, List<string> urls) GetURLs()
        {
            var defaultUrls = SketchAPI.GetDefaultFactoryUrl();

            var urls = PlayerPrefs.GetString(factoryUrlKey, defaultUrls.url).Split(";").ToList();
            var names = PlayerPrefs.GetString(factoryUrlNameKey, defaultUrls.name).Split(";").ToList();

            return (names, urls);
        }

        public static (List<string> names, List<string> urls, string selectedName, string selectedUrl) GetURLsAndSelected()
        {
            var defaultUrls = SketchAPI.GetDefaultFactoryUrl();

            var urls = PlayerPrefs.GetString(factoryUrlKey, defaultUrls.url).Split(";").ToList();
            var names = PlayerPrefs.GetString(factoryUrlNameKey, defaultUrls.name).Split(";").ToList();
            var selected = PlayerPrefs.GetString(factoryUrlSelectedKey, defaultUrls.name);

            if(urls.Count != names.Count)
            {
                UnityEngine.Debug.LogError($"URLs and names have a different count. Resetting all.\nURLs was: {urls.ToString<string>()}\nNames was: {names.ToString<string>()}");
                urls = new List<string>() { defaultUrls.url };
                names = new List<string>() { defaultUrls.name };
            }

            string selectedUrL;
            if (names.IndexOf(selected) >= 0 && names.IndexOf(selected) < urls.Count)
                selectedUrL = urls[names.IndexOf(selected)];
            else
                selectedUrL = urls.FirstOrDefault();

            return (names, urls, selected, selectedUrL);
        }

        public static (string selectedName, string selectedUrl) GetSelected()
        {
            (List<string> names, List<string> urls, string selectedName, string selectedUrl) = GetURLsAndSelected();
            return (selectedName, selectedUrl);
        }

        public static void SetSelectedUrl(string selectedName, string selectedUrl)
        {
            var defaultUrls = SketchAPI.GetDefaultFactoryUrl();

            var urls = PlayerPrefs.GetString(factoryUrlKey, defaultUrls.url).Split(";").ToList();
            var names = PlayerPrefs.GetString(factoryUrlNameKey, defaultUrls.name).Split(";").ToList();

            var urlOk = urls.Contains(selectedUrl);
            var nameOk = names.Contains(selectedName);

            if (!urlOk && !nameOk)
            {
                urls.Add(selectedUrl);
                names.Add(selectedName);
            }
            else if (!urlOk)
            {
                int i = 1;
                while (names.Contains(selectedName + "_" + i.ToString()))
                    i++;

                selectedName += "_" + i.ToString();
                urls.Add(selectedUrl);
                names.Add(selectedName);
            }
            else if (!nameOk)
            {
                selectedName = names[urls.IndexOf(selectedUrl)];
            }

            var surls = urls == null || urls.Count() == 0 ? "" : urls.Aggregate((a, b) => a + ';' + b);
            var snames = names == null || names.Count() == 0 ? "" : names.Aggregate((a, b) => a + ';' + b);


            PlayerPrefs.SetString(factoryUrlKey, surls);
            PlayerPrefs.SetString(factoryUrlNameKey, snames);
            PlayerPrefs.SetString(factoryUrlSelectedKey, selectedName);

            PlayerPrefs.Save();
        }

        public static void SetSelectedUrl(List<string> names, List<string> urls, string selectedName)
        {
            var nameOk = names.Contains(selectedName);

            if (!nameOk)
            {
                UnityEngine.Debug.LogError("Selected name is not in urls names");
                return;
            }

            var surls = urls == null || urls.Count() == 0 ? "" : urls.Aggregate((a, b) => a + ';' + b);
            var snames = names == null || names.Count() == 0 ? "" : names.Aggregate((a, b) => a + ';' + b);

            PlayerPrefs.SetString(factoryUrlKey, surls);
            PlayerPrefs.SetString(factoryUrlNameKey, snames);
            PlayerPrefs.SetString(factoryUrlSelectedKey, selectedName);

            PlayerPrefs.Save();
        }
    }
}