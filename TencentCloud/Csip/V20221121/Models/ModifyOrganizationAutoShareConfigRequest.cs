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

    public class ModifyOrganizationAutoShareConfigRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Auto-share switch. true indicates enabling or modifying the auto-share configuration, and false indicates disabling auto-share.<br>Note: When disabling, only Enabled=false can be passed in. Passing in other fields returns a parameter error. Disabling only stops subsequent auto-sharing and does not revoke existing shares.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Enabled")]
        public bool? Enabled{ get; set; }

        /// <summary>
        /// <p>AppID of the order account that serves as the sharing source.<br>Note: This parameter is required when Enabled is true. It must be the administrator or delegated administrator account of the current organization, and it must be able to manage all organization members (a delegated administrator that can manage only some members cannot be selected). You can obtain this value through the DescribeOrganizationAutoShareConfig API.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OwnerAppID")]
        public long? OwnerAppID{ get; set; }

        /// <summary>
        /// <p>Account scope for auto-sharing. Valid values:<br>ALL: All organization accounts<br>ADMIN: Administrator and delegated administrators<br>Note: This parameter is required when Enabled is true.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AccountScope")]
        public string AccountScope{ get; set; }

        /// <summary>
        /// <p>List of billing modules for which auto-sharing is enabled.<br>Valid values:<br>AKSK: Cloud API anomaly monitoring<br>DNS: DNS threat monitoring<br>SDL: Log analysis<br>DSPM: Data security posture management<br>CSPM: Cloud security posture management<br>CWP: Host security<br>IMAGE_SCAN: Container image scanning<br>CONTAINER: Container security<br>NET_SCAN: Network vulnerability scanning<br>RASP: Application protection<br>Note: This parameter is required when Enabled is true. Pass in at least one item, up to 9 items, and duplicates are not supported. Modules of the same order table cannot be passed in at the same time. COS audit does not support organization auto-sharing. Use the ModifyCosAuditMonitorAccount API to maintain sharing.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModuleList")]
        public string[] ModuleList{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Enabled", this.Enabled);
            this.SetParamSimple(map, prefix + "OwnerAppID", this.OwnerAppID);
            this.SetParamSimple(map, prefix + "AccountScope", this.AccountScope);
            this.SetParamArraySimple(map, prefix + "ModuleList.", this.ModuleList);
        }
    }
}

