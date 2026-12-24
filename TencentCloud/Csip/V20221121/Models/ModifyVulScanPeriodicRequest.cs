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

    public class ModifyVulScanPeriodicRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Periodic scan switch. Valid values: 0 (off) and 1 (on).</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public long? Status{ get; set; }

        /// <summary>
        /// <p>Vulnerability type.</p><p>Valid values:</p><ul><li>LINUX: Linux software vulnerability</li><li>WINDOWS: Windows system patch</li><li>WEB_CMS: Web-CMS vulnerability</li><li>APPLICATION: Application vulnerability</li><li>EMERGENCY: Emergency vulnerability</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VulCategory")]
        public string[] VulCategory{ get; set; }

        /// <summary>
        /// <p>Vulnerability severity.</p><p>Valid values:</p><ul><li>LOW: Low</li><li>MEDIUM: Medium</li><li>HIGH: High</li><li>CRITICAL: Critical</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Level")]
        public string[] Level{ get; set; }

        /// <summary>
        /// <p>Scan mode. Valid values: VersionCompare (version comparison), POC (POC detection), and VersionComparePOC (version comparison + POC detection).</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Method")]
        public string Method{ get; set; }

        /// <summary>
        /// <p>Start time (09:00:00).</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StartTime")]
        public string StartTime{ get; set; }

        /// <summary>
        /// <p>End time (18:00:00).</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EndTime")]
        public string EndTime{ get; set; }

        /// <summary>
        /// <p>Asset scope. Valid values: 0 (all assets), 1 (selected assets), 2 (excluded assets), and 3 (automatic asset matching).</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AssetRange")]
        public long? AssetRange{ get; set; }

        /// <summary>
        /// <p>Periodic scan type.</p><p>Valid values:</p><ul><li>1: Daily</li><li>2: Weekly</li><li>3: Monthly</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CycleType")]
        public ulong? CycleType{ get; set; }

        /// <summary>
        /// <p>Scan timeout period.</p><p>Unit: Seconds.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Timeout")]
        public ulong? Timeout{ get; set; }

        /// <summary>
        /// <p>Periodic value.</p><p>Valid range: [1, 31].</p><p>Unit: Day of the week or day of the month.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CycleValue")]
        public ulong?[] CycleValue{ get; set; }

        /// <summary>
        /// <p>Member id of the organization account.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MemberId")]
        public string[] MemberId{ get; set; }

        /// <summary>
        /// <p>Asset list (list of instance_id).</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AssetList")]
        public string[] AssetList{ get; set; }

        /// <summary>
        /// <p>Whether to run the synchronized configuration. Valid values: 0 (not allowed) and 1 (allowed).</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AllowSync")]
        public ulong? AllowSync{ get; set; }

        /// <summary>
        /// <p>Whether the administrator account has enabled automatic configuration synchronization. Valid values: 0 (disabled) and 1 (enabled).</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnableSync")]
        public ulong? EnableSync{ get; set; }

        /// <summary>
        /// <p>AppIDs of the accounts to which the configuration is synchronized.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SyncTo")]
        public ulong?[] SyncTo{ get; set; }

        /// <summary>
        /// <p>Tag ID.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TagIds")]
        public ulong?[] TagIds{ get; set; }

        /// <summary>
        /// <p>Prioritize the use of Tencent Cloud software sources.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PreferCloudSource")]
        public bool? PreferCloudSource{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamArraySimple(map, prefix + "VulCategory.", this.VulCategory);
            this.SetParamArraySimple(map, prefix + "Level.", this.Level);
            this.SetParamSimple(map, prefix + "Method", this.Method);
            this.SetParamSimple(map, prefix + "StartTime", this.StartTime);
            this.SetParamSimple(map, prefix + "EndTime", this.EndTime);
            this.SetParamSimple(map, prefix + "AssetRange", this.AssetRange);
            this.SetParamSimple(map, prefix + "CycleType", this.CycleType);
            this.SetParamSimple(map, prefix + "Timeout", this.Timeout);
            this.SetParamArraySimple(map, prefix + "CycleValue.", this.CycleValue);
            this.SetParamArraySimple(map, prefix + "MemberId.", this.MemberId);
            this.SetParamArraySimple(map, prefix + "AssetList.", this.AssetList);
            this.SetParamSimple(map, prefix + "AllowSync", this.AllowSync);
            this.SetParamSimple(map, prefix + "EnableSync", this.EnableSync);
            this.SetParamArraySimple(map, prefix + "SyncTo.", this.SyncTo);
            this.SetParamArraySimple(map, prefix + "TagIds.", this.TagIds);
            this.SetParamSimple(map, prefix + "PreferCloudSource", this.PreferCloudSource);
        }
    }
}

