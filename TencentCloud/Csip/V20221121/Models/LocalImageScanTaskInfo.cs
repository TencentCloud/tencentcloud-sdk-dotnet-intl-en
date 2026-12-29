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

    public class LocalImageScanTaskInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Task ID.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Id")]
        public ulong? Id{ get; set; }

        /// <summary>
        /// <p>Scheduled scan task id.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TimedScanConfigId")]
        public ulong? TimedScanConfigId{ get; set; }

        /// <summary>
        /// <p>Automatic matching mode.</p><p>Valid values:</p><ul><li>BY_CLUSTER: Select by cluster.</li><li>LATEST_VERSION: Scan only the latest image version.</li><li>LOCAL_IMAGE: Local image.</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AutoMatchMode")]
        public string[] AutoMatchMode{ get; set; }

        /// <summary>
        /// <p>Scan asset mode.</p><p>Valid values:</p><ul><li>ALL: All.</li><li>MANUAL: Manual selection.</li><li>AUTO_MATCH: Automatic matching.</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ScopeMode")]
        public string ScopeMode{ get; set; }

        /// <summary>
        /// <p>Task trigger type.</p><p>Valid values:</p><ul><li>TIMED: Scheduled task.</li><li>MANUAL: Manual trigger.</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TriggerType")]
        public string TriggerType{ get; set; }

        /// <summary>
        /// <p>Scan category.</p><p>Valid values:</p><ul><li>CVE: Vulnerability.</li><li>RISK: Risk.</li><li>VIRUS: Trojan.</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ScanType")]
        public string[] ScanType{ get; set; }

        /// <summary>
        /// <p>id of the scanned image.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImageIds")]
        public ulong?[] ImageIds{ get; set; }

        /// <summary>
        /// <p>Task status.</p><p>Valid values:</p><ul><li>RUNNING: Running.</li><li>SUCCESS: Succeeded.</li><li>TIMEOUT: Timed out.</li><li>FAILED: Failed.</li><li>CANCELLED: Cancelled.</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public string Status{ get; set; }

        /// <summary>
        /// <p>Account name to which the scheduled task belongs.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OwnerAccountName")]
        public string OwnerAccountName{ get; set; }

        /// <summary>
        /// <p>appid of the account to which the scheduled task belongs.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OwnerAppId")]
        public ulong? OwnerAppId{ get; set; }

        /// <summary>
        /// <p>uin of the account to which the scheduled task belongs.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OwnerUin")]
        public string OwnerUin{ get; set; }

        /// <summary>
        /// <p>Number of scanned images.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ScanImageCount")]
        public ulong? ScanImageCount{ get; set; }

        /// <summary>
        /// <p>Number of successfully scanned images.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SuccessImageCount")]
        public ulong? SuccessImageCount{ get; set; }

        /// <summary>
        /// <p>Number of images that failed to be scanned.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FailureImageCount")]
        public ulong? FailureImageCount{ get; set; }

        /// <summary>
        /// <p>Number of images ignored by the task.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IgnoredImageCount")]
        public ulong? IgnoredImageCount{ get; set; }

        /// <summary>
        /// <p>Number of images cancelled by the task.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CancelledImageCount")]
        public ulong? CancelledImageCount{ get; set; }

        /// <summary>
        /// <p>Scan start time.</p><p>Format: hh:mm</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ScanStartTime")]
        public string ScanStartTime{ get; set; }

        /// <summary>
        /// <p>Scan stop time.</p><p>Format: hh:mm</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ScanEndTime")]
        public string ScanEndTime{ get; set; }

        /// <summary>
        /// <p>Timeout period, in seconds.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Timeout")]
        public ulong? Timeout{ get; set; }

        /// <summary>
        /// <p>Reason for task cancellation.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CancelReason")]
        public string CancelReason{ get; set; }

        /// <summary>
        /// <p>Task name.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// <p>Scan task scheduling configuration.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Schedule")]
        public ImageScanScheduleConfig Schedule{ get; set; }

        /// <summary>
        /// <p>Scan task target.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Target")]
        public ImageScanAssetTarget Target{ get; set; }

        /// <summary>
        /// <p>Scan task filtering configuration.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Filter")]
        public ImageScanRegistryFilter Filter{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Id", this.Id);
            this.SetParamSimple(map, prefix + "TimedScanConfigId", this.TimedScanConfigId);
            this.SetParamArraySimple(map, prefix + "AutoMatchMode.", this.AutoMatchMode);
            this.SetParamSimple(map, prefix + "ScopeMode", this.ScopeMode);
            this.SetParamSimple(map, prefix + "TriggerType", this.TriggerType);
            this.SetParamArraySimple(map, prefix + "ScanType.", this.ScanType);
            this.SetParamArraySimple(map, prefix + "ImageIds.", this.ImageIds);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "OwnerAccountName", this.OwnerAccountName);
            this.SetParamSimple(map, prefix + "OwnerAppId", this.OwnerAppId);
            this.SetParamSimple(map, prefix + "OwnerUin", this.OwnerUin);
            this.SetParamSimple(map, prefix + "ScanImageCount", this.ScanImageCount);
            this.SetParamSimple(map, prefix + "SuccessImageCount", this.SuccessImageCount);
            this.SetParamSimple(map, prefix + "FailureImageCount", this.FailureImageCount);
            this.SetParamSimple(map, prefix + "IgnoredImageCount", this.IgnoredImageCount);
            this.SetParamSimple(map, prefix + "CancelledImageCount", this.CancelledImageCount);
            this.SetParamSimple(map, prefix + "ScanStartTime", this.ScanStartTime);
            this.SetParamSimple(map, prefix + "ScanEndTime", this.ScanEndTime);
            this.SetParamSimple(map, prefix + "Timeout", this.Timeout);
            this.SetParamSimple(map, prefix + "CancelReason", this.CancelReason);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamObj(map, prefix + "Schedule.", this.Schedule);
            this.SetParamObj(map, prefix + "Target.", this.Target);
            this.SetParamObj(map, prefix + "Filter.", this.Filter);
        }
    }
}

