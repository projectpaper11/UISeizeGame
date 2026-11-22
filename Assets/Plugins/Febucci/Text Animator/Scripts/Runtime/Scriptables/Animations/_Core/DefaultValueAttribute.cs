using System;
using Febucci.UI.Core;
using Febucci.UI;

namespace Scriptables.Animations._Core
{
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = true, Inherited = true)]
    public class DefaultValueAttribute : Attribute
    {
        public readonly string variableName;
        public readonly float variableValue;
        
        public DefaultValueAttribute(string variableName, float variableValue)
        {
            this.variableName = variableName;
            this.variableValue = variableValue;
        }
    }
}