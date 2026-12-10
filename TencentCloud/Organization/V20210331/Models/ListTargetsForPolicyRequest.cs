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

namespace TencentCloud.Organization.V20210331.Models
{
    using System.Collections.Generic;

    public class ListTargetsForPolicyRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Policy ID.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PolicyId")]
        public ulong? PolicyId{ get; set; }

        /// <summary>
        /// Items per page, which should be greater than 0 and less than or equal to 200. The default value is 20.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Rp")]
        public ulong? Rp{ get; set; }

        /// <summary>
        /// Page number, which starts from 1 and cannot exceed 200. The default value is 1.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Page")]
        public ulong? Page{ get; set; }

        /// <summary>
        /// Policy type. Valid values: All, User, and Node.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TargetType")]
        public string TargetType{ get; set; }

        /// <summary>
        /// Policy type. Valid values: SERVICE_CONTROL_POLICY: service control policy; TAG_POLICY: tag policy. The default value is SERVICE_CONTROL_POLICY.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PolicyType")]
        public string PolicyType{ get; set; }

        /// <summary>
        /// Search by multiple policy IDs, separated by spaces.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Keyword")]
        public string Keyword{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "PolicyId", this.PolicyId);
            this.SetParamSimple(map, prefix + "Rp", this.Rp);
            this.SetParamSimple(map, prefix + "Page", this.Page);
            this.SetParamSimple(map, prefix + "TargetType", this.TargetType);
            this.SetParamSimple(map, prefix + "PolicyType", this.PolicyType);
            this.SetParamSimple(map, prefix + "Keyword", this.Keyword);
        }
    }
}

