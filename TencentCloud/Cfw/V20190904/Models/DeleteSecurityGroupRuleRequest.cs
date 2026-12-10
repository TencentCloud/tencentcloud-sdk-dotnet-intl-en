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

namespace TencentCloud.Cfw.V20190904.Models
{
    using System.Collections.Generic;

    public class DeleteSecurityGroupRuleRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// ID of the rule to delete
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Id")]
        public ulong? Id{ get; set; }

        /// <summary>
        /// Tencent Cloud region (abbreviation)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Area")]
        public string Area{ get; set; }

        /// <summary>
        /// Direction. 0: outbound; 1: inbound
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Direction")]
        public ulong? Direction{ get; set; }

        /// <summary>
        /// Indicates whether to delete the reverse rule. 0: no; 1: yes
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsDelReverse")]
        public ulong? IsDelReverse{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Id", this.Id);
            this.SetParamSimple(map, prefix + "Area", this.Area);
            this.SetParamSimple(map, prefix + "Direction", this.Direction);
            this.SetParamSimple(map, prefix + "IsDelReverse", this.IsDelReverse);
        }
    }
}

