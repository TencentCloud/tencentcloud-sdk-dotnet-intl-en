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

namespace TencentCloud.Emr.V20190103.Models
{
    using System.Collections.Generic;

    public class CBSInstance : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Cloud disk ID.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DiskId")]
        public string DiskId{ get; set; }

        /// <summary>
        /// Cloud disk type.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DiskUsage")]
        public string DiskUsage{ get; set; }

        /// <summary>
        /// Cloud disk name.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DiskName")]
        public string DiskName{ get; set; }

        /// <summary>
        /// Cloud disk size.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DiskSize")]
        public long? DiskSize{ get; set; }

        /// <summary>
        /// Cloud disk media type.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DiskType")]
        public string DiskType{ get; set; }

        /// <summary>
        /// Whether to delete it with the instance.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeleteWithInstance")]
        public bool? DeleteWithInstance{ get; set; }

        /// <summary>
        /// Cloud disk billing mode.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DiskChargeType")]
        public string DiskChargeType{ get; set; }

        /// <summary>
        /// Cloud disk running status.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DiskState")]
        public string DiskState{ get; set; }

        /// <summary>
        /// Whether to perform auto-renewal.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RenewFlag")]
        public string RenewFlag{ get; set; }

        /// <summary>
        /// Expiration time.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeadlineTime")]
        public string DeadlineTime{ get; set; }

        /// <summary>
        /// Whether the cloud disk is mounted on the CVM.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Attached")]
        public bool? Attached{ get; set; }

        /// <summary>
        /// Days remaining until disk expiration.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DifferDaysOfDeadline")]
        public long? DifferDaysOfDeadline{ get; set; }

        /// <summary>
        /// ID of the CVM instance to which this cloud disk is currently mounted.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceIdList")]
        public string[] InstanceIdList{ get; set; }

        /// <summary>
        /// ID of the CVM to which the cloud disk is mounted.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceId")]
        public string InstanceId{ get; set; }

        /// <summary>
        /// Whether the cloud disk is a shared cloud disk.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Shareable")]
        public bool? Shareable{ get; set; }

        /// <summary>
        /// EMR node ID.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EmrResourceId")]
        public string EmrResourceId{ get; set; }

        /// <summary>
        /// Committed use expiration time.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UnderwriteExpiredTime")]
        public string UnderwriteExpiredTime{ get; set; }

        /// <summary>
        /// Tag.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tags")]
        public TagInfo[] Tags{ get; set; }

        /// <summary>
        /// Cloud disk additional performance value. Unit: MB/s.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ThroughputPerformance")]
        public long? ThroughputPerformance{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "DiskId", this.DiskId);
            this.SetParamSimple(map, prefix + "DiskUsage", this.DiskUsage);
            this.SetParamSimple(map, prefix + "DiskName", this.DiskName);
            this.SetParamSimple(map, prefix + "DiskSize", this.DiskSize);
            this.SetParamSimple(map, prefix + "DiskType", this.DiskType);
            this.SetParamSimple(map, prefix + "DeleteWithInstance", this.DeleteWithInstance);
            this.SetParamSimple(map, prefix + "DiskChargeType", this.DiskChargeType);
            this.SetParamSimple(map, prefix + "DiskState", this.DiskState);
            this.SetParamSimple(map, prefix + "RenewFlag", this.RenewFlag);
            this.SetParamSimple(map, prefix + "DeadlineTime", this.DeadlineTime);
            this.SetParamSimple(map, prefix + "Attached", this.Attached);
            this.SetParamSimple(map, prefix + "DifferDaysOfDeadline", this.DifferDaysOfDeadline);
            this.SetParamArraySimple(map, prefix + "InstanceIdList.", this.InstanceIdList);
            this.SetParamSimple(map, prefix + "InstanceId", this.InstanceId);
            this.SetParamSimple(map, prefix + "Shareable", this.Shareable);
            this.SetParamSimple(map, prefix + "EmrResourceId", this.EmrResourceId);
            this.SetParamSimple(map, prefix + "UnderwriteExpiredTime", this.UnderwriteExpiredTime);
            this.SetParamArrayObj(map, prefix + "Tags.", this.Tags);
            this.SetParamSimple(map, prefix + "ThroughputPerformance", this.ThroughputPerformance);
        }
    }
}

