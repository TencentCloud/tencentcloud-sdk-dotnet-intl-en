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

    public class CreateRiskCenterScanTaskRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Task name.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskName")]
        public string TaskName{ get; set; }

        /// <summary>
        /// 0: Full Scan; 1: Specified Asset Scan; 2: Excluded Asset Scan; 3: Manual Entry Scan. 1 and 2 require the Assets field; 3 requires SelfDefiningAssets.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ScanAssetType")]
        public long? ScanAssetType{ get; set; }

        /// <summary>
        /// Scan items. port/poc/weakpass/webcontent/configrisk/exposedserver.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ScanItem")]
        public string[] ScanItem{ get; set; }

        /// <summary>
        /// 0: Periodic Task; 1: Scan Now; 2: Scheduled Scan; 3: Custom. If 0, 2, 3, ScanPlanContent is required.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ScanPlanType")]
        public long? ScanPlanType{ get; set; }

        /// <summary>
        /// Group Account Member ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MemberId")]
        public string[] MemberId{ get; set; }

        /// <summary>
        /// Scanned Asset Information List
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Assets")]
        public TaskAssetObject[] Assets{ get; set; }

        /// <summary>
        /// Scan Plan Details
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ScanPlanContent")]
        public string ScanPlanContent{ get; set; }

        /// <summary>
        /// IP/Domain/URL Array
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SelfDefiningAssets")]
        public string[] SelfDefiningAssets{ get; set; }

        /// <summary>
        /// Request initiation source. `vss` refers to Vulnerability Scan Service. Users of CSC should fill in `csip`. Default value: `csip`.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ScanFrom")]
        public string ScanFrom{ get; set; }

        /// <summary>
        /// Advanced configuration
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskAdvanceCFG")]
        public TaskAdvanceCFG TaskAdvanceCFG{ get; set; }

        /// <summary>
        /// Checkup Mode. 0: Standard Mode; 1: Quick Mode; 2: Advanced Mode. Standard Mode by default.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskMode")]
        public long? TaskMode{ get; set; }

        /// <summary>
        /// Asset tag
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tags")]
        public AssetTag Tags{ get; set; }

        /// <summary>
        /// webhook URL for task completion callback
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FinishWebHook")]
        public string FinishWebHook{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "TaskName", this.TaskName);
            this.SetParamSimple(map, prefix + "ScanAssetType", this.ScanAssetType);
            this.SetParamArraySimple(map, prefix + "ScanItem.", this.ScanItem);
            this.SetParamSimple(map, prefix + "ScanPlanType", this.ScanPlanType);
            this.SetParamArraySimple(map, prefix + "MemberId.", this.MemberId);
            this.SetParamArrayObj(map, prefix + "Assets.", this.Assets);
            this.SetParamSimple(map, prefix + "ScanPlanContent", this.ScanPlanContent);
            this.SetParamArraySimple(map, prefix + "SelfDefiningAssets.", this.SelfDefiningAssets);
            this.SetParamSimple(map, prefix + "ScanFrom", this.ScanFrom);
            this.SetParamObj(map, prefix + "TaskAdvanceCFG.", this.TaskAdvanceCFG);
            this.SetParamSimple(map, prefix + "TaskMode", this.TaskMode);
            this.SetParamObj(map, prefix + "Tags.", this.Tags);
            this.SetParamSimple(map, prefix + "FinishWebHook", this.FinishWebHook);
        }
    }
}

