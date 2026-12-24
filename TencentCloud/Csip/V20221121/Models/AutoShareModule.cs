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

    public class AutoShareModule : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Billing module
        /// Valid values:
        /// AKSK: Cloud API anomaly monitoring
        /// DNS: DNS threat monitoring
        /// SDL: Log analysis
        /// DSPM: Data security posture management
        /// CSPM: Cloud security posture management
        /// CWP: Host security
        /// IMAGE_SCAN: Container image scanning
        /// CONTAINER: Container security
        /// NET_SCAN: Network vulnerability scanning.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Module")]
        public string Module{ get; set; }

        /// <summary>
        /// Indicates whether the module is enabled in the saved configuration. true indicates that automatic sharing is enabled, and false indicates that it is not enabled.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Enabled")]
        public bool? Enabled{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Module", this.Module);
            this.SetParamSimple(map, prefix + "Enabled", this.Enabled);
        }
    }
}

