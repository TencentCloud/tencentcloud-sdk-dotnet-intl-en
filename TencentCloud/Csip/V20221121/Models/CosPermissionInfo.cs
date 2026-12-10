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

namespace TencentCloud.Csip.V20221121.Models
{
    using System.Collections.Generic;

    public class CosPermissionInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Permission source
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PermissionSource")]
        public string PermissionSource{ get; set; }

        /// <summary>
        /// Permission content
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PermissionContent")]
        public string PermissionContent{ get; set; }

        /// <summary>
        /// Authorize resources
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GrantResource")]
        public string GrantResource{ get; set; }

        /// <summary>
        /// Authorize the action
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GrantAction")]
        public string GrantAction{ get; set; }

        /// <summary>
        /// Authorization conditions
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GrantCondition")]
        public string GrantCondition{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "PermissionSource", this.PermissionSource);
            this.SetParamSimple(map, prefix + "PermissionContent", this.PermissionContent);
            this.SetParamSimple(map, prefix + "GrantResource", this.GrantResource);
            this.SetParamSimple(map, prefix + "GrantAction", this.GrantAction);
            this.SetParamSimple(map, prefix + "GrantCondition", this.GrantCondition);
        }
    }
}

