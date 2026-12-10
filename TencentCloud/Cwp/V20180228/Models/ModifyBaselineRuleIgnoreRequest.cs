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

namespace TencentCloud.Cwp.V20180228.Models
{
    using System.Collections.Generic;

    public class ModifyBaselineRuleIgnoreRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Rule name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RuleName")]
        public string RuleName{ get; set; }

        /// <summary>
        /// Asset type [0: all Professional and Ultimate editions|1: ID | 2: IP]
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AssetType")]
        public long? AssetType{ get; set; }

        /// <summary>
        /// Rule ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RuleId")]
        public long? RuleId{ get; set; }

        /// <summary>
        /// Related item
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ItemIds")]
        public long?[] ItemIds{ get; set; }

        /// <summary>
        /// Host ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HostIds")]
        public string[] HostIds{ get; set; }

        /// <summary>
        /// Host IP address
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HostIps")]
        public string[] HostIps{ get; set; }

        /// <summary>
        /// Whether to select all filters
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SelectAll")]
        public long? SelectAll{ get; set; }

        /// <summary>
        /// <li>ItemName - string - Required: No - Item name</li>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Filters")]
        public Filter[] Filters{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "RuleName", this.RuleName);
            this.SetParamSimple(map, prefix + "AssetType", this.AssetType);
            this.SetParamSimple(map, prefix + "RuleId", this.RuleId);
            this.SetParamArraySimple(map, prefix + "ItemIds.", this.ItemIds);
            this.SetParamArraySimple(map, prefix + "HostIds.", this.HostIds);
            this.SetParamArraySimple(map, prefix + "HostIps.", this.HostIps);
            this.SetParamSimple(map, prefix + "SelectAll", this.SelectAll);
            this.SetParamArrayObj(map, prefix + "Filters.", this.Filters);
        }
    }
}

