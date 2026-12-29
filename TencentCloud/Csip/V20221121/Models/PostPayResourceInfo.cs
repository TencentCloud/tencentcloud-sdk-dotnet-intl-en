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

    public class PostPayResourceInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Postpaid module
        /// Valid values:
        /// COS_AUDIT_POST: postpaid object storage anomaly detection
        /// SKILL_SCAN_POST: postpaid Skill security detection
        /// CONTAINER_POST: postpaid container security elastic scaling
        /// CWP_POST: postpaid host security elastic scaling
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Module")]
        public string Module{ get; set; }

        /// <summary>
        /// Postpaid resource status
        /// Valid values:
        /// NOT_OPENED: not activated
        /// NORMAL: normal
        /// ISOLATED: isolated
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public string Status{ get; set; }

        /// <summary>
        /// Postpaid resource ID. It is an empty string when the service is not activated.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceId")]
        public string ResourceId{ get; set; }

        /// <summary>
        /// Resource start time. If no resource exists or the start time is empty, 1970-01-01T00:00:00Z is returned.
        /// Parameter format: YYYY-MM-DDTHH:mm:ssZ (ISO8601 format)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BeginTime")]
        public string BeginTime{ get; set; }

        /// <summary>
        /// Billing items currently activated for the resource. It is returned in both normal and isolated states, and is an empty array when the service is not activated.
        /// Postpaid purchase does not limit billing items. Whether it takes effect depends on whether it includes the expected items corresponding to the prepaid configuration, which can be used to determine whether a configuration change is required.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InquireKeys")]
        public string[] InquireKeys{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Module", this.Module);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "ResourceId", this.ResourceId);
            this.SetParamSimple(map, prefix + "BeginTime", this.BeginTime);
            this.SetParamArraySimple(map, prefix + "InquireKeys.", this.InquireKeys);
        }
    }
}

