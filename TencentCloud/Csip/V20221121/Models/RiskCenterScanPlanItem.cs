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

    public class RiskCenterScanPlanItem : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Scan plan ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ID")]
        public ulong? ID{ get; set; }

        /// <summary>
        /// Plan creator appid.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateAppID")]
        public ulong? CreateAppID{ get; set; }

        /// <summary>
        /// Scan plan name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ScanPlanName")]
        public string ScanPlanName{ get; set; }

        /// <summary>
        /// Scanning schedule expression
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ScanPlanContent")]
        public string ScanPlanContent{ get; set; }

        /// <summary>
        /// Scan module (1: Network Scan; 2: agentless scan)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ScanModule")]
        public ulong? ScanModule{ get; set; }

        /// <summary>
        /// Scan items
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ScanItem")]
        public string ScanItem{ get; set; }

        /// <summary>
        /// Asset scan type (0: all assets; 1: removed assets; 2: custom assets; 3: core assets)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ScanAssetType")]
        public ulong? ScanAssetType{ get; set; }

        /// <summary>
        /// Number of scanned specified accounts
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TargetAppIDCount")]
        public ulong? TargetAppIDCount{ get; set; }

        /// <summary>
        /// Number of scanned assets
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AssetCount")]
        public ulong? AssetCount{ get; set; }

        /// <summary>
        /// Number of removed assets
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExcludeAssetCount")]
        public ulong? ExcludeAssetCount{ get; set; }

        /// <summary>
        /// Scanning plan enabled status
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ScanPlanStatus")]
        public string ScanPlanStatus{ get; set; }

        /// <summary>
        /// Number of executed tasks in the plan
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskCount")]
        public ulong? TaskCount{ get; set; }

        /// <summary>
        /// Time zone
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ScanPlanTimezone")]
        public string ScanPlanTimezone{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ID", this.ID);
            this.SetParamSimple(map, prefix + "CreateAppID", this.CreateAppID);
            this.SetParamSimple(map, prefix + "ScanPlanName", this.ScanPlanName);
            this.SetParamSimple(map, prefix + "ScanPlanContent", this.ScanPlanContent);
            this.SetParamSimple(map, prefix + "ScanModule", this.ScanModule);
            this.SetParamSimple(map, prefix + "ScanItem", this.ScanItem);
            this.SetParamSimple(map, prefix + "ScanAssetType", this.ScanAssetType);
            this.SetParamSimple(map, prefix + "TargetAppIDCount", this.TargetAppIDCount);
            this.SetParamSimple(map, prefix + "AssetCount", this.AssetCount);
            this.SetParamSimple(map, prefix + "ExcludeAssetCount", this.ExcludeAssetCount);
            this.SetParamSimple(map, prefix + "ScanPlanStatus", this.ScanPlanStatus);
            this.SetParamSimple(map, prefix + "TaskCount", this.TaskCount);
            this.SetParamSimple(map, prefix + "ScanPlanTimezone", this.ScanPlanTimezone);
        }
    }
}

