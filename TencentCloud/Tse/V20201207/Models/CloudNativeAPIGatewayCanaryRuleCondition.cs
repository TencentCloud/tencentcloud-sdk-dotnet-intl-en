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

namespace TencentCloud.Tse.V20201207.Models
{
    using System.Collections.Generic;

    public class CloudNativeAPIGatewayCanaryRuleCondition : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Condition type, support path, method, query, header, cookie, body, and system.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Type")]
        public string Type{ get; set; }

        /// <summary>
        /// Parameter name.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Key")]
        public string Key{ get; set; }

        /// <summary>
        /// Operator, supports "le", "eq", "lt", "ne", "ge", "gt", "regex", "exists", "in", "not in", "prefix", "exact", "regex"
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Operator")]
        public string Operator{ get; set; }

        /// <summary>
        /// Target parameter value
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Value")]
        public string Value{ get; set; }

        /// <summary>
        /// Separator. This parameter is valid only when Operator is in or not in. Supported values: comma, semicolon, space, line break.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Delimiter")]
        public string Delimiter{ get; set; }

        /// <summary>
        /// Global configuration Id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GlobalConfigId")]
        public string GlobalConfigId{ get; set; }

        /// <summary>
        /// Global configuration name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GlobalConfigName")]
        public string GlobalConfigName{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Type", this.Type);
            this.SetParamSimple(map, prefix + "Key", this.Key);
            this.SetParamSimple(map, prefix + "Operator", this.Operator);
            this.SetParamSimple(map, prefix + "Value", this.Value);
            this.SetParamSimple(map, prefix + "Delimiter", this.Delimiter);
            this.SetParamSimple(map, prefix + "GlobalConfigId", this.GlobalConfigId);
            this.SetParamSimple(map, prefix + "GlobalConfigName", this.GlobalConfigName);
        }
    }
}

