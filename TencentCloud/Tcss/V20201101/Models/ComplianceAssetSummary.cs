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

namespace TencentCloud.Tcss.V20201101.Models
{
    using System.Collections.Generic;

    public class ComplianceAssetSummary : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Asset type
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AssetType")]
        public string AssetType{ get; set; }

        /// <summary>
        /// Whether it is the first check. This parameter is used together with `CheckStatus`.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsCustomerFirstCheck")]
        public bool? IsCustomerFirstCheck{ get; set; }

        /// <summary>
        /// Check status
        /// 
        /// `CHECK_UNINIT`: Feature not enabled.
        /// 
        /// `CHECK_INIT`: To be checked.
        /// 
        /// `CHECK_RUNNING`: Checking.
        /// 
        /// `CHECK_FINISHED`: Checked.
        /// 
        /// `CHECK_FAILED`: Check failed.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CheckStatus")]
        public string CheckStatus{ get; set; }

        /// <summary>
        /// The detection progress of this category is a number between 0 and 100. If not in progress, field not found.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CheckProgress")]
        public float? CheckProgress{ get; set; }

        /// <summary>
        /// Number of check items that the asset passed
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PassedPolicyItemCount")]
        public ulong? PassedPolicyItemCount{ get; set; }

        /// <summary>
        /// Number of check items that the asset failed
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FailedPolicyItemCount")]
        public ulong? FailedPolicyItemCount{ get; set; }

        /// <summary>
        /// Number of critical check items that the asset failed
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FailedCriticalPolicyItemCount")]
        public ulong? FailedCriticalPolicyItemCount{ get; set; }

        /// <summary>
        /// Number of high-risk check items that the asset failed
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FailedHighRiskPolicyItemCount")]
        public ulong? FailedHighRiskPolicyItemCount{ get; set; }

        /// <summary>
        /// Number of medium-risk check items that the asset failed
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FailedMediumRiskPolicyItemCount")]
        public ulong? FailedMediumRiskPolicyItemCount{ get; set; }

        /// <summary>
        /// Number of low-risk check items that the asset failed
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FailedLowRiskPolicyItemCount")]
        public ulong? FailedLowRiskPolicyItemCount{ get; set; }

        /// <summary>
        /// Number of prompt check items of the asset
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NoticePolicyItemCount")]
        public ulong? NoticePolicyItemCount{ get; set; }

        /// <summary>
        /// Number of assets that passed the check
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PassedAssetCount")]
        public ulong? PassedAssetCount{ get; set; }

        /// <summary>
        /// Number of assets that failed the check
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FailedAssetCount")]
        public ulong? FailedAssetCount{ get; set; }

        /// <summary>
        /// Asset compliance rate. Value range: 0-100.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AssetPassedRate")]
        public float? AssetPassedRate{ get; set; }

        /// <summary>
        /// Number of assets that failed the check
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ScanFailedAssetCount")]
        public ulong? ScanFailedAssetCount{ get; set; }

        /// <summary>
        /// Time taken for last detection, in seconds.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CheckCostTime")]
        public float? CheckCostTime{ get; set; }

        /// <summary>
        /// Last detection time.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LastCheckTime")]
        public string LastCheckTime{ get; set; }

        /// <summary>
        /// Scheduled check rule
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PeriodRule")]
        public CompliancePeriodTaskRule PeriodRule{ get; set; }

        /// <summary>
        /// Total Number of Enabled Check Items
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OpenPolicyItemCount")]
        public ulong? OpenPolicyItemCount{ get; set; }

        /// <summary>
        /// Total Number of Ignored Check Items
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IgnoredPolicyItemCount")]
        public ulong? IgnoredPolicyItemCount{ get; set; }

        /// <summary>
        /// Total number of detection items.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TotalPolicyItemCount")]
        public ulong? TotalPolicyItemCount{ get; set; }

        /// <summary>
        /// Detection hosts
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DetectHostCount")]
        public ulong? DetectHostCount{ get; set; }

        /// <summary>
        /// Remaining time of the current task, in seconds.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LeftTime")]
        public ulong? LeftTime{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "AssetType", this.AssetType);
            this.SetParamSimple(map, prefix + "IsCustomerFirstCheck", this.IsCustomerFirstCheck);
            this.SetParamSimple(map, prefix + "CheckStatus", this.CheckStatus);
            this.SetParamSimple(map, prefix + "CheckProgress", this.CheckProgress);
            this.SetParamSimple(map, prefix + "PassedPolicyItemCount", this.PassedPolicyItemCount);
            this.SetParamSimple(map, prefix + "FailedPolicyItemCount", this.FailedPolicyItemCount);
            this.SetParamSimple(map, prefix + "FailedCriticalPolicyItemCount", this.FailedCriticalPolicyItemCount);
            this.SetParamSimple(map, prefix + "FailedHighRiskPolicyItemCount", this.FailedHighRiskPolicyItemCount);
            this.SetParamSimple(map, prefix + "FailedMediumRiskPolicyItemCount", this.FailedMediumRiskPolicyItemCount);
            this.SetParamSimple(map, prefix + "FailedLowRiskPolicyItemCount", this.FailedLowRiskPolicyItemCount);
            this.SetParamSimple(map, prefix + "NoticePolicyItemCount", this.NoticePolicyItemCount);
            this.SetParamSimple(map, prefix + "PassedAssetCount", this.PassedAssetCount);
            this.SetParamSimple(map, prefix + "FailedAssetCount", this.FailedAssetCount);
            this.SetParamSimple(map, prefix + "AssetPassedRate", this.AssetPassedRate);
            this.SetParamSimple(map, prefix + "ScanFailedAssetCount", this.ScanFailedAssetCount);
            this.SetParamSimple(map, prefix + "CheckCostTime", this.CheckCostTime);
            this.SetParamSimple(map, prefix + "LastCheckTime", this.LastCheckTime);
            this.SetParamObj(map, prefix + "PeriodRule.", this.PeriodRule);
            this.SetParamSimple(map, prefix + "OpenPolicyItemCount", this.OpenPolicyItemCount);
            this.SetParamSimple(map, prefix + "IgnoredPolicyItemCount", this.IgnoredPolicyItemCount);
            this.SetParamSimple(map, prefix + "TotalPolicyItemCount", this.TotalPolicyItemCount);
            this.SetParamSimple(map, prefix + "DetectHostCount", this.DetectHostCount);
            this.SetParamSimple(map, prefix + "LeftTime", this.LeftTime);
        }
    }
}

