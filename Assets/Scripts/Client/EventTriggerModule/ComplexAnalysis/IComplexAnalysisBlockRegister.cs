using System;
using Utility;

namespace UApp.Client.Controllers.Triggers.CSA.Interfaces
{
    public interface IComplexAnalysisBlockRegister
    {
        public ComponentRegisterEntry GetEntry(string key);
        public string GetKey(Type type);
    }
}
