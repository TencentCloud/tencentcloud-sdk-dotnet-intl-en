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

    public class CosRiskBucketInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// appid
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AppId")]
        public long? AppId{ get; set; }

        /// <summary>
        /// Bucket name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BucketName")]
        public string BucketName{ get; set; }

        /// <summary>
        /// Bucket region.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BucketRegion")]
        public string BucketRegion{ get; set; }

        /// <summary>
        /// Bucket remark information
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BucketMarker")]
        public string BucketMarker{ get; set; }

        /// <summary>
        /// Bucket uin
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BucketUin")]
        public string BucketUin{ get; set; }

        /// <summary>
        /// uin nickname
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BucketNickName")]
        public string BucketNickName{ get; set; }

        /// <summary>
        /// uin root account nickname
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BucketMainNickName")]
        public string BucketMainNickName{ get; set; }

        /// <summary>
        /// uin identity
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BucketIdentify")]
        public long? BucketIdentify{ get; set; }

        /// <summary>
        /// Risk detection time in Unix timestamp in milliseconds
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LastScanTimestamp")]
        public long? LastScanTimestamp{ get; set; }

        /// <summary>
        /// Status Information
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HandleStatus")]
        public long? HandleStatus{ get; set; }

        /// <summary>
        /// Risk name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PolicyName")]
        public string PolicyName{ get; set; }

        /// <summary>
        /// Risk type
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PolicyType")]
        public long? PolicyType{ get; set; }

        /// <summary>
        /// Policy ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PolicyId")]
        public long? PolicyId{ get; set; }

        /// <summary>
        /// Policy level
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PolicyLevel")]
        public long? PolicyLevel{ get; set; }

        /// <summary>
        /// Policy description
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PolicyDescription")]
        public string PolicyDescription{ get; set; }

        /// <summary>
        /// Access method
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BucketAccessWay")]
        public string BucketAccessWay{ get; set; }

        /// <summary>
        /// Tag information.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BucketTagInfo")]
        public string BucketTagInfo{ get; set; }

        /// <summary>
        /// Risk id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RiskId")]
        public long? RiskId{ get; set; }

        /// <summary>
        /// cos region code value
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BucketRegionCode")]
        public string BucketRegionCode{ get; set; }

        /// <summary>
        /// Whether automatic monitoring is enabled. 0: disabled. 1: enabled.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BucketMonitorStatus")]
        public ulong? BucketMonitorStatus{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "AppId", this.AppId);
            this.SetParamSimple(map, prefix + "BucketName", this.BucketName);
            this.SetParamSimple(map, prefix + "BucketRegion", this.BucketRegion);
            this.SetParamSimple(map, prefix + "BucketMarker", this.BucketMarker);
            this.SetParamSimple(map, prefix + "BucketUin", this.BucketUin);
            this.SetParamSimple(map, prefix + "BucketNickName", this.BucketNickName);
            this.SetParamSimple(map, prefix + "BucketMainNickName", this.BucketMainNickName);
            this.SetParamSimple(map, prefix + "BucketIdentify", this.BucketIdentify);
            this.SetParamSimple(map, prefix + "LastScanTimestamp", this.LastScanTimestamp);
            this.SetParamSimple(map, prefix + "HandleStatus", this.HandleStatus);
            this.SetParamSimple(map, prefix + "PolicyName", this.PolicyName);
            this.SetParamSimple(map, prefix + "PolicyType", this.PolicyType);
            this.SetParamSimple(map, prefix + "PolicyId", this.PolicyId);
            this.SetParamSimple(map, prefix + "PolicyLevel", this.PolicyLevel);
            this.SetParamSimple(map, prefix + "PolicyDescription", this.PolicyDescription);
            this.SetParamSimple(map, prefix + "BucketAccessWay", this.BucketAccessWay);
            this.SetParamSimple(map, prefix + "BucketTagInfo", this.BucketTagInfo);
            this.SetParamSimple(map, prefix + "RiskId", this.RiskId);
            this.SetParamSimple(map, prefix + "BucketRegionCode", this.BucketRegionCode);
            this.SetParamSimple(map, prefix + "BucketMonitorStatus", this.BucketMonitorStatus);
        }
    }
}

