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

    public class DescribePostPayStatusRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// List of postpaid modules. A single request supports 1 to 100 items, and duplicate items are automatically deduplicated.
        /// Valid values:
        /// COS_AUDIT_POST: postpaid object storage anomaly detection
        /// SKILL_SCAN_POST: postpaid Skill security scan
        /// CONTAINER_POST: postpaid elastic scale-out for container security
        /// CWP_POST: postpaid elastic scale-out for host security
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModuleList")]
        public string[] ModuleList{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArraySimple(map, prefix + "ModuleList.", this.ModuleList);
        }
    }
}

