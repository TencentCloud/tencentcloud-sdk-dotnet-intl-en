/*
 * Copyright (c) 2018-2025 Tencent. All Rights Reserved.
 *
 * Licensed under the Apache License, Version 2.0 (the "License");
 * you may not use this file except in compliance with the License.
 * You may obtain a copy of the License at
 *
 *     http://www.apache.org/licenses/LICENSE-2.0
 *
 * Unless required by applicable law or agreed to in writing,
 * software distributed under the License is distributed on an
 * "AS IS" BASIS, WITHOUT WARRANTIES OR CONDITIONS OF ANY
 * KIND, either express or implied.  See the License for the
 * specific language governing permissions and limitations
 * under the License.
 */

namespace TencentCloud.Cynosdb.V20190107.Models
{
    using System.Collections.Generic;

    public class ParamInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Current value
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CurrentValue")]
        public string CurrentValue{ get; set; }

        /// <summary>
        /// Default value
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Default")]
        public string Default{ get; set; }

        /// <summary>
        /// Available option list when the parameter is enum, string, or bool.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnumValue")]
        public string[] EnumValue{ get; set; }

        /// <summary>
        /// Maximum value when the parameter type is float/integer.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Max")]
        public string Max{ get; set; }

        /// <summary>
        /// Minimum value when the parameter type is float/integer
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Min")]
        public string Min{ get; set; }

        /// <summary>
        /// Parameter name.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ParamName")]
        public string ParamName{ get; set; }

        /// <summary>
        /// Whether a restart is required.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NeedReboot")]
        public long? NeedReboot{ get; set; }

        /// <summary>
        /// Parameter type: integer, float, string, enum, or bool.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ParamType")]
        public string ParamType{ get; set; }

        /// <summary>
        /// Match type. multiVal and regex are used when the parameter type is string.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MatchType")]
        public string MatchType{ get; set; }

        /// <summary>
        /// Match the target value. For multiVal, separate each key with a semicolon (;).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MatchValue")]
        public string MatchValue{ get; set; }

        /// <summary>
        /// Parameter description.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }

        /// <summary>
        /// Whether it is a global parameter
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsGlobal")]
        public long? IsGlobal{ get; set; }

        /// <summary>
        /// Whether the parameter is modifiable
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModifiableInfo")]
        public ModifiableInfo ModifiableInfo{ get; set; }

        /// <summary>
        /// Whether it is a function
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsFunc")]
        public bool? IsFunc{ get; set; }

        /// <summary>
        /// Function
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Func")]
        public string Func{ get; set; }

        /// <summary>
        /// Default formula style for parameters that support formulas
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FuncPattern")]
        public string FuncPattern{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "CurrentValue", this.CurrentValue);
            this.SetParamSimple(map, prefix + "Default", this.Default);
            this.SetParamArraySimple(map, prefix + "EnumValue.", this.EnumValue);
            this.SetParamSimple(map, prefix + "Max", this.Max);
            this.SetParamSimple(map, prefix + "Min", this.Min);
            this.SetParamSimple(map, prefix + "ParamName", this.ParamName);
            this.SetParamSimple(map, prefix + "NeedReboot", this.NeedReboot);
            this.SetParamSimple(map, prefix + "ParamType", this.ParamType);
            this.SetParamSimple(map, prefix + "MatchType", this.MatchType);
            this.SetParamSimple(map, prefix + "MatchValue", this.MatchValue);
            this.SetParamSimple(map, prefix + "Description", this.Description);
            this.SetParamSimple(map, prefix + "IsGlobal", this.IsGlobal);
            this.SetParamObj(map, prefix + "ModifiableInfo.", this.ModifiableInfo);
            this.SetParamSimple(map, prefix + "IsFunc", this.IsFunc);
            this.SetParamSimple(map, prefix + "Func", this.Func);
            this.SetParamSimple(map, prefix + "FuncPattern", this.FuncPattern);
        }
    }
}

