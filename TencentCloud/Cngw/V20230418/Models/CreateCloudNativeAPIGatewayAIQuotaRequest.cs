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

namespace TencentCloud.Cngw.V20230418.Models
{
    using System.Collections.Generic;

    public class CreateCloudNativeAPIGatewayAIQuotaRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Gateway instance id.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GatewayId")]
        public string GatewayId{ get; set; }

        /// <summary>
        /// <p>Resource type.</p><p>Enumeration values:</p><ul><li>Consumer: Consumer</li><li>ConsumerGroup: Consumer group / organization node</li><li>ModelService: Model service</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceType")]
        public string ResourceType{ get; set; }

        /// <summary>
        /// <p>Quota type.</p><p>Enumeration values:</p><ul><li>RequestCount: number of requests</li><li>TotalToken: total number of tokens</li><li>Cost: cost</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QuotaType")]
        public string QuotaType{ get; set; }

        /// <summary>
        /// <p>Quota period.</p><p>Enumeration values:</p><ul><li>Day: day</li><li>Week: week</li><li>Month: month</li><li>Year: year</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PeriodUnit")]
        public string PeriodUnit{ get; set; }

        /// <summary>
        /// <p>Consumer ID. When ResourceType=ConsumerGroup, enter the organization node UUID.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceId")]
        public string ResourceId{ get; set; }

        /// <summary>
        /// <p>Start.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Enabled")]
        public bool? Enabled{ get; set; }

        /// <summary>
        /// <p>Quota.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QuotaLimit")]
        public ulong? QuotaLimit{ get; set; }

        /// <summary>
        /// <p>Quota exceeded behavior.</p><p>Enumeration values:</p><ul><li>Reject: rejects requests</li><li>AllowOverage: allows requests to exceed the quota</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExceedAction")]
        public string ExceedAction{ get; set; }

        /// <summary>
        /// <p>Whether cache is counted.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CacheHitStat")]
        public string CacheHitStat{ get; set; }

        /// <summary>
        /// <p>Sub-resource scope of a quota resource at the Consumer granularity.</p><p>Enumeration values:</p><ul><li>All: all sub-resources of a quota resource</li><li>Specified: specified sub-resources of a quota resource</li></ul><p>Required when switching the scope (All/Specified). If not passed, the scope is not switched.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Scope")]
        public string Scope{ get; set; }

        /// <summary>
        /// <p>Quota resource type at the Consumer granularity.</p><p>Enumeration values:</p><ul><li>ModelService: model service</li></ul><p>Default value: ModelService</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubResourceType")]
        public string SubResourceType{ get; set; }

        /// <summary>
        /// <p>List of sub-resource information of the quota resource at the Consumer granularity.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubResources")]
        public AIGWQuotaSubItem[] SubResources{ get; set; }

        /// <summary>
        /// <p>Whether to set the overage percentage. This parameter is available only in the AllowOverage scenario for consumers. It must be set to false for Consumer groups.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SetExceedPercentage")]
        public bool? SetExceedPercentage{ get; set; }

        /// <summary>
        /// <p>Overage percentage. This parameter is set only when SetExceedPercentage is enabled for consumers. Value range: 1–100. Consumer groups do not support overage percentage.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExceedPercentage")]
        public ulong? ExceedPercentage{ get; set; }

        /// <summary>
        /// <p>Monthly carryover switch. Default value: false. It can be set to true only when PeriodUnit is Month, ResourceType is Consumer, SubResourceType is ModelService, and Scope is All.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QuotaCarryOverEnabled")]
        public bool? QuotaCarryOverEnabled{ get; set; }

        /// <summary>
        /// <p>Maximum carryover quota at the end of the month. This field is required when QuotaCarryOverEnabled=true, and the value must be &gt;0 and ≤ QuotaLimit. This field is ignored when QuotaCarryOverEnabled=false.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QuotaCarryOverLimit")]
        public ulong? QuotaCarryOverLimit{ get; set; }

        /// <summary>
        /// <p>Required only when ResourceType=User. Each configures an independent quota for each user. Specified configures an independent quota for a specified user. For the same sub-resource type, quota type, and period, enabled rules for specified users take precedence.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UserScope")]
        public string UserScope{ get; set; }

        /// <summary>
        /// <p>Required when UserScope=Specified. Omit or pass an empty string when UserScope=Each. After removing leading and trailing ASCII whitespace, the length must be 1–128 bytes. The value is case-sensitive and can contain only letters, digits, and the characters _ - . @.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UserId")]
        public string UserId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "GatewayId", this.GatewayId);
            this.SetParamSimple(map, prefix + "ResourceType", this.ResourceType);
            this.SetParamSimple(map, prefix + "QuotaType", this.QuotaType);
            this.SetParamSimple(map, prefix + "PeriodUnit", this.PeriodUnit);
            this.SetParamSimple(map, prefix + "ResourceId", this.ResourceId);
            this.SetParamSimple(map, prefix + "Enabled", this.Enabled);
            this.SetParamSimple(map, prefix + "QuotaLimit", this.QuotaLimit);
            this.SetParamSimple(map, prefix + "ExceedAction", this.ExceedAction);
            this.SetParamSimple(map, prefix + "CacheHitStat", this.CacheHitStat);
            this.SetParamSimple(map, prefix + "Scope", this.Scope);
            this.SetParamSimple(map, prefix + "SubResourceType", this.SubResourceType);
            this.SetParamArrayObj(map, prefix + "SubResources.", this.SubResources);
            this.SetParamSimple(map, prefix + "SetExceedPercentage", this.SetExceedPercentage);
            this.SetParamSimple(map, prefix + "ExceedPercentage", this.ExceedPercentage);
            this.SetParamSimple(map, prefix + "QuotaCarryOverEnabled", this.QuotaCarryOverEnabled);
            this.SetParamSimple(map, prefix + "QuotaCarryOverLimit", this.QuotaCarryOverLimit);
            this.SetParamSimple(map, prefix + "UserScope", this.UserScope);
            this.SetParamSimple(map, prefix + "UserId", this.UserId);
        }
    }
}

