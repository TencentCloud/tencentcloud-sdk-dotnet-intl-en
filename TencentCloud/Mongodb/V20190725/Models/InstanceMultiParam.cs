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

namespace TencentCloud.Mongodb.V20190725.Models
{
    using System.Collections.Generic;

    public class InstanceMultiParam : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Current parameter value.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CurrentValue")]
        public string CurrentValue{ get; set; }

        /// <summary>
        /// Default parameter value.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DefaultValue")]
        public string DefaultValue{ get; set; }

        /// <summary>
        /// Reference value range.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnumValue")]
        public string[] EnumValue{ get; set; }

        /// <summary>
        /// Whether a restart is required for the parameters to take effect after modification.
        ///  - 1: Restart is required for the parameters to take effect.
        ///  - 0: Restart is not required. Once set, the parameters take effect immediately.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NeedRestart")]
        public string NeedRestart{ get; set; }

        /// <summary>
        /// Parameter name.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ParamName")]
        public string ParamName{ get; set; }

        /// <summary>
        /// Whether the parameter values are used during running.
        ///  - 1. parameter values used during running.
        ///  - 0: parameter values not used during running.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public ulong? Status{ get; set; }

        /// <summary>
        /// Parameter description.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tips")]
        public string[] Tips{ get; set; }

        /// <summary>
        /// Describes the type of the current values. Default value: multi.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ValueType")]
        public string ValueType{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "CurrentValue", this.CurrentValue);
            this.SetParamSimple(map, prefix + "DefaultValue", this.DefaultValue);
            this.SetParamArraySimple(map, prefix + "EnumValue.", this.EnumValue);
            this.SetParamSimple(map, prefix + "NeedRestart", this.NeedRestart);
            this.SetParamSimple(map, prefix + "ParamName", this.ParamName);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamArraySimple(map, prefix + "Tips.", this.Tips);
            this.SetParamSimple(map, prefix + "ValueType", this.ValueType);
        }
    }
}

