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

    public class HostVulOverview : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Number of vulnerabilities to fix immediately (number of vulnerabilities with a VPR rating of URGENT)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UrgentRepairCount")]
        public ulong? UrgentRepairCount{ get; set; }

        /// <summary>
        /// <p>Hosts with vulnerability protection enabled</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DefendHostCount")]
        public ulong? DefendHostCount{ get; set; }

        /// <summary>
        /// <p>Total number of hosts</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TotalHostCount")]
        public ulong? TotalHostCount{ get; set; }

        /// <summary>
        /// <p>Total number of fixed vulnerabilities</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FixedVulCount")]
        public ulong? FixedVulCount{ get; set; }

        /// <summary>
        /// <p>Number of Linux software vulnerabilities</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LinuxVulCount")]
        public ulong? LinuxVulCount{ get; set; }

        /// <summary>
        /// <p>Number of Windows system patches</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WindowVulCount")]
        public ulong? WindowVulCount{ get; set; }

        /// <summary>
        /// <p>Number of Web-CMS vulnerabilities</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WebCMSVulCount")]
        public ulong? WebCMSVulCount{ get; set; }

        /// <summary>
        /// <p>Number of application vulnerabilities</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AppVulCount")]
        public ulong? AppVulCount{ get; set; }

        /// <summary>
        /// <p>Number of emergency vulnerabilities</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EmergencyCount")]
        public ulong? EmergencyCount{ get; set; }

        /// <summary>
        /// <p>Total vulnerabilities in the vulnerability knowledge base</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VulItemCount")]
        public ulong? VulItemCount{ get; set; }

        /// <summary>
        /// <p>Latest scan time</p><p>Parameter format: YYYY-MM-DDTHH:mm:ssZ</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LatestScanTime")]
        public string LatestScanTime{ get; set; }

        /// <summary>
        /// <p>Whether period scanning is enabled</p><p>Enumeration values:</p><ul><li>1: Enabled</li><li>0: Not enabled</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnableTimingScan")]
        public ulong? EnableTimingScan{ get; set; }

        /// <summary>
        /// <p>Number of critical fixes</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CriticalRepairCount")]
        public ulong? CriticalRepairCount{ get; set; }

        /// <summary>
        /// <p>Number of critically fixed Linux vulnerabilities</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CriticalRepairLinuxVulCount")]
        public ulong? CriticalRepairLinuxVulCount{ get; set; }

        /// <summary>
        /// <p>Number of severely fixed application vulnerabilities</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CriticalRepairAppVulCount")]
        public ulong? CriticalRepairAppVulCount{ get; set; }

        /// <summary>
        /// <p>Number of critical Web-CMS vulnerabilities fixed</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CriticalRepairWebCMSVulCount")]
        public ulong? CriticalRepairWebCMSVulCount{ get; set; }

        /// <summary>
        /// <p>Number of critical fixes for emergency vulnerabilities</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CriticalRepairEmergencyCount")]
        public ulong? CriticalRepairEmergencyCount{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "UrgentRepairCount", this.UrgentRepairCount);
            this.SetParamSimple(map, prefix + "DefendHostCount", this.DefendHostCount);
            this.SetParamSimple(map, prefix + "TotalHostCount", this.TotalHostCount);
            this.SetParamSimple(map, prefix + "FixedVulCount", this.FixedVulCount);
            this.SetParamSimple(map, prefix + "LinuxVulCount", this.LinuxVulCount);
            this.SetParamSimple(map, prefix + "WindowVulCount", this.WindowVulCount);
            this.SetParamSimple(map, prefix + "WebCMSVulCount", this.WebCMSVulCount);
            this.SetParamSimple(map, prefix + "AppVulCount", this.AppVulCount);
            this.SetParamSimple(map, prefix + "EmergencyCount", this.EmergencyCount);
            this.SetParamSimple(map, prefix + "VulItemCount", this.VulItemCount);
            this.SetParamSimple(map, prefix + "LatestScanTime", this.LatestScanTime);
            this.SetParamSimple(map, prefix + "EnableTimingScan", this.EnableTimingScan);
            this.SetParamSimple(map, prefix + "CriticalRepairCount", this.CriticalRepairCount);
            this.SetParamSimple(map, prefix + "CriticalRepairLinuxVulCount", this.CriticalRepairLinuxVulCount);
            this.SetParamSimple(map, prefix + "CriticalRepairAppVulCount", this.CriticalRepairAppVulCount);
            this.SetParamSimple(map, prefix + "CriticalRepairWebCMSVulCount", this.CriticalRepairWebCMSVulCount);
            this.SetParamSimple(map, prefix + "CriticalRepairEmergencyCount", this.CriticalRepairEmergencyCount);
        }
    }
}

