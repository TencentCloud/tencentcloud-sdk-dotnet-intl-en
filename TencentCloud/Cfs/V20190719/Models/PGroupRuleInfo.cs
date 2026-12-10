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

namespace TencentCloud.Cfs.V20190719.Models
{
    using System.Collections.Generic;

    public class PGroupRuleInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Rule ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RuleId")]
        public string RuleId{ get; set; }

        /// <summary>
        /// Accessible Client IP
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AuthClientIp")]
        public string AuthClientIp{ get; set; }

        /// <summary>
        /// Read-write permissions. Wherein, "RO" indicates read-only and "RW" indicates read-write.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RWPermission")]
        public string RWPermission{ get; set; }

        /// <summary>
        /// all_squash: All access users (including root users) are mapped to anonymous users or groups.
        /// no_all_squash: All access users (including root users) retain their original UID/GID information.
        /// root_squash: Maps root users to anonymous users or groups, while non-root users retain their original UID/GID information.
        /// no_root_squash: The effect is the same as that of no_all_squash. All access users (including root users) retain their original UID/GID information.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UserPermission")]
        public string UserPermission{ get; set; }

        /// <summary>
        /// Rule priority. The parameter range is 1–100. "1" indicates the highest and "100" indicates the lowest.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Priority")]
        public long? Priority{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "RuleId", this.RuleId);
            this.SetParamSimple(map, prefix + "AuthClientIp", this.AuthClientIp);
            this.SetParamSimple(map, prefix + "RWPermission", this.RWPermission);
            this.SetParamSimple(map, prefix + "UserPermission", this.UserPermission);
            this.SetParamSimple(map, prefix + "Priority", this.Priority);
        }
    }
}

