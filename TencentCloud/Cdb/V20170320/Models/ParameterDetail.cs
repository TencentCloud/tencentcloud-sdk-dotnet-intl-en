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

namespace TencentCloud.Cdb.V20170320.Models
{
    using System.Collections.Generic;

    public class ParameterDetail : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Parameter name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// Parameter type. Valid values: `integer`, `enum`, `float`, `string`, `func`
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ParamType")]
        public string ParamType{ get; set; }

        /// <summary>
        /// Default value of the parameter
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Default")]
        public string Default{ get; set; }

        /// <summary>
        /// Parameter description
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }

        /// <summary>
        /// Current value of the parameter
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CurrentValue")]
        public string CurrentValue{ get; set; }

        /// <summary>
        /// Whether the database needs to be restarted for the modified parameter to take effect. Value range: 0 (no); 1 (yes)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NeedReboot")]
        public long? NeedReboot{ get; set; }

        /// <summary>
        /// Maximum value of the parameter
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Max")]
        public long? Max{ get; set; }

        /// <summary>
        /// Minimum value of the parameter
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Min")]
        public long? Min{ get; set; }

        /// <summary>
        /// Enumerated values of the parameter. It is null if the parameter is non-enumerated
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnumValue")]
        public string[] EnumValue{ get; set; }

        /// <summary>
        /// Maximum parameter value, which is valid only when `ParamType` is set to `func`
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaxFunc")]
        public string MaxFunc{ get; set; }

        /// <summary>
        /// Minimum parameter value, which is valid only when `ParamType` is set to `func`
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MinFunc")]
        public string MinFunc{ get; set; }

        /// <summary>
        /// Whether the parameter cannot be modified
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsNotSupportEdit")]
        public bool? IsNotSupportEdit{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "ParamType", this.ParamType);
            this.SetParamSimple(map, prefix + "Default", this.Default);
            this.SetParamSimple(map, prefix + "Description", this.Description);
            this.SetParamSimple(map, prefix + "CurrentValue", this.CurrentValue);
            this.SetParamSimple(map, prefix + "NeedReboot", this.NeedReboot);
            this.SetParamSimple(map, prefix + "Max", this.Max);
            this.SetParamSimple(map, prefix + "Min", this.Min);
            this.SetParamArraySimple(map, prefix + "EnumValue.", this.EnumValue);
            this.SetParamSimple(map, prefix + "MaxFunc", this.MaxFunc);
            this.SetParamSimple(map, prefix + "MinFunc", this.MinFunc);
            this.SetParamSimple(map, prefix + "IsNotSupportEdit", this.IsNotSupportEdit);
        }
    }
}

