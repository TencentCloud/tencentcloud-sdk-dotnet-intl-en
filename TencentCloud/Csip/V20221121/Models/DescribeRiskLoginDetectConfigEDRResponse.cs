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

    public class DescribeRiskLoginDetectConfigEDRResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Overseas IP login switch: 0 - off, 1 - on</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OverseasIPEnable")]
        public ulong? OverseasIPEnable{ get; set; }

        /// <summary>
        /// <p>Overseas IP logon alarm level: 0 high risk, 1 notification, 2 medium risk, 3 low risk</p><p>Enumeration values:</p><ul><li>0: High risk</li><li>1: Notification</li><li>2: Medium risk</li><li>3: Low risk</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OverseasIPLevel")]
        public ulong? OverseasIPLevel{ get; set; }

        /// <summary>
        /// <p>IP unusual location switch: 0-off 1-on</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UnusualAreaEnable")]
        public ulong? UnusualAreaEnable{ get; set; }

        /// <summary>
        /// <p>Alarm level for IP login from an unusual location: 0: high risk, 1: notification, 2: medium risk, 3: low risk</p><p>Enumeration values:</p><ul><li>0: High risk</li><li>1: Notification</li><li>2: Medium risk</li><li>3: Low risk</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UnusualAreaLevel")]
        public ulong? UnusualAreaLevel{ get; set; }

        /// <summary>
        /// <p>Non-working hours login switch: 0-off 1-on</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OffWorkTimeEnable")]
        public ulong? OffWorkTimeEnable{ get; set; }

        /// <summary>
        /// <p>Non-working time login alarm level: 0 high risk, 1 notification, 2 medium risk, 3 low risk</p><p>Enumeration values:</p><ul><li>0: High risk</li><li>1: Notification</li><li>2: Medium risk</li><li>3: Low risk</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OffWorkTimeLevel")]
        public ulong? OffWorkTimeLevel{ get; set; }

        /// <summary>
        /// <p>Valid working hours start from, HH:MM (00:00-23:59)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WorkTimeStart")]
        public string WorkTimeStart{ get; set; }

        /// <summary>
        /// <p>Valid working hours end at, HH:MM (00:00-23:59)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WorkTimeEnd")]
        public string WorkTimeEnd{ get; set; }

        /// <summary>
        /// <p>Effective week, separate with commas 1-7 (1=Monday). An empty string means all</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WorkDays")]
        public string WorkDays{ get; set; }

        /// <summary>
        /// <p>Login baseline automatic learning switch: 0-off 1-on</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AutoLearnEnable")]
        public ulong? AutoLearnEnable{ get; set; }

        /// <summary>
        /// <p>Effective asset scope: 0 - specified hosts (Quuids or TagIds hit) 1 - all hosts</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Scope")]
        public ulong? Scope{ get; set; }

        /// <summary>
        /// <p>Selected host QUUID list (valid when Scope=0)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Quuids")]
        public string[] Quuids{ get; set; }

        /// <summary>
        /// <p>Host QUUID removal list, highest priority, takes effect for ALL scopes</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExcludeQuuids")]
        public string[] ExcludeQuuids{ get; set; }

        /// <summary>
        /// <p>Security center tag ID list (OR with Quuids when Scope=0)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TagIds")]
        public string[] TagIds{ get; set; }

        /// <summary>
        /// <p>true indicates the tenant has no configuration record, and this response is a default configuration constructed by payment level (not saved to the database); false indicates a saved configuration in the database</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsDefault")]
        public bool? IsDefault{ get; set; }

        /// <summary>
        /// <p>Last modification time (YYYY-MM-DD HH:MM:SS). It is an empty string when IsDefault=true.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModifyTime")]
        public string ModifyTime{ get; set; }

        /// <summary>
        /// The unique request ID, generated by the server, will be returned for every request (if the request fails to reach the server for other reasons, the request will not obtain a RequestId). RequestId is required for locating a problem.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RequestId")]
        public string RequestId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "OverseasIPEnable", this.OverseasIPEnable);
            this.SetParamSimple(map, prefix + "OverseasIPLevel", this.OverseasIPLevel);
            this.SetParamSimple(map, prefix + "UnusualAreaEnable", this.UnusualAreaEnable);
            this.SetParamSimple(map, prefix + "UnusualAreaLevel", this.UnusualAreaLevel);
            this.SetParamSimple(map, prefix + "OffWorkTimeEnable", this.OffWorkTimeEnable);
            this.SetParamSimple(map, prefix + "OffWorkTimeLevel", this.OffWorkTimeLevel);
            this.SetParamSimple(map, prefix + "WorkTimeStart", this.WorkTimeStart);
            this.SetParamSimple(map, prefix + "WorkTimeEnd", this.WorkTimeEnd);
            this.SetParamSimple(map, prefix + "WorkDays", this.WorkDays);
            this.SetParamSimple(map, prefix + "AutoLearnEnable", this.AutoLearnEnable);
            this.SetParamSimple(map, prefix + "Scope", this.Scope);
            this.SetParamArraySimple(map, prefix + "Quuids.", this.Quuids);
            this.SetParamArraySimple(map, prefix + "ExcludeQuuids.", this.ExcludeQuuids);
            this.SetParamArraySimple(map, prefix + "TagIds.", this.TagIds);
            this.SetParamSimple(map, prefix + "IsDefault", this.IsDefault);
            this.SetParamSimple(map, prefix + "ModifyTime", this.ModifyTime);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

