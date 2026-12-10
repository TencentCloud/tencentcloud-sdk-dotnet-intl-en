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

    public class ModifyCSIPLicenseBindsRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Resource ID (designated binding to which order)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceId")]
        public string ResourceId{ get; set; }

        /// <summary>
        /// <p>List of instance IDs to be bound (optional when IsAll=true)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceIDs")]
        public string[] InstanceIDs{ get; set; }

        /// <summary>
        /// <p>Whether to bind all unbound machines (when true, the difference is automatically calculated)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsAll")]
        public bool? IsAll{ get; set; }

        /// <summary>
        /// <p>Authorized version. Enumeration values: ENTERPRISE_HP (flagship edition) / ADVANCED_HP (pro edition) / RASP (RASP). It is recommended to use this parameter. Choose either this parameter or InquireKey.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LicenseType")]
        public string LicenseType{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ResourceId", this.ResourceId);
            this.SetParamArraySimple(map, prefix + "InstanceIDs.", this.InstanceIDs);
            this.SetParamSimple(map, prefix + "IsAll", this.IsAll);
            this.SetParamSimple(map, prefix + "LicenseType", this.LicenseType);
        }
    }
}

