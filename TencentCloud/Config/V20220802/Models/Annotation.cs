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

namespace TencentCloud.Config.V20220802.Models
{
    using System.Collections.Generic;

    public class Annotation : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Current actual resource configuration. A length of 0 to 256 characters indicates non-compliant resource configuration.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Configuration")]
        public string Configuration{ get; set; }

        /// <summary>
        /// Expected resource configuration. A length of 0 to 256 characters indicates compliant resource configuration.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DesiredValue")]
        public string DesiredValue{ get; set; }

        /// <summary>
        /// Comparison operator between current and desired configuration of the resource. Length is 0-16 characters. This field may be empty when custom rule reporting evaluation result.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Operator")]
        public string Operator{ get; set; }

        /// <summary>
        /// JSON path of current configuration in resource attribute structure. Length is 0-256 characters. This field may be empty when custom rule reporting evaluation result.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Property")]
        public string Property{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Configuration", this.Configuration);
            this.SetParamSimple(map, prefix + "DesiredValue", this.DesiredValue);
            this.SetParamSimple(map, prefix + "Operator", this.Operator);
            this.SetParamSimple(map, prefix + "Property", this.Property);
        }
    }
}

