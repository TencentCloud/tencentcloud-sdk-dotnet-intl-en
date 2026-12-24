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

    public class AIGWQuotaRelationListItem : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Id")]
        public string Id{ get; set; }

        /// <summary>
        /// <p>Resource type: Consumer or ConsumerGroup (consumer group/organization node).</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceType")]
        public string ResourceType{ get; set; }

        /// <summary>
        /// <p>Resource ID. For Consumer, pass the consumer ID. For ConsumerGroup, pass the consumer group UUID in the organization view, which is the same as ConsumerGroupId. Do not use the legacy cg-* ID, external organization ID, or Kong internal consumer group UUID.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceId")]
        public string ResourceId{ get; set; }

        /// <summary>
        /// <p>Resource name.</p><p>For example, the consumer name.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceName")]
        public string ResourceName{ get; set; }

        /// <summary>
        /// <p>Quota type.</p><p>Enumeration values:</p><ul><li>RequestCount: number of requests</li><li>TotalToken: total tokens</li><li>Cost: cost</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QuotaType")]
        public string QuotaType{ get; set; }

        /// <summary>
        /// <p>Quota period: Day, Week, Month, Year, or Unlimit (not reset by period; does not mean unlimited quota).</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PeriodUnit")]
        public string PeriodUnit{ get; set; }

        /// <summary>
        /// <p>Quota.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QuotaLimit")]
        public ulong? QuotaLimit{ get; set; }

        /// <summary>
        /// <p>Enable.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Enabled")]
        public bool? Enabled{ get; set; }

        /// <summary>
        /// <p>Quota scope of a resource object at the Consumer granularity. Valid values: all model services (All) or specified model services (Specified).</p><p>Enumeration values:</p><ul><li>All: all</li><li>Specified: specified model services</li></ul><p>Default value: All</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Scope")]
        public string Scope{ get; set; }

        /// <summary>
        /// <p>Resource type of the quota at the Consumer granularity, such as "model service".</p><p>Enumeration values:</p><ul><li>ModelService: model service</li></ul><p>Default value: ModelService</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubResourceType")]
        public string SubResourceType{ get; set; }

        /// <summary>
        /// <p>If the Consumer granularity quota supports specified sub-resource quotas, this item is the number of sub-resource quotas.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubResourceCount")]
        public ulong? SubResourceCount{ get; set; }

        /// <summary>
        /// <p>Creation time.</p><p>Format: YYYY-MM-DD hh:mm:ss.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public string CreateTime{ get; set; }

        /// <summary>
        /// <p>Update time.</p><p>Parameter format: YYYY-MM-DD hh:mm:ss</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModifyTime")]
        public string ModifyTime{ get; set; }

        /// <summary>
        /// <p>Rule source: Manual, Default (consumer default rule), or DefaultPolicy (default policy template). For ConsumerGroup, only Manual is supported in this release.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Source")]
        public string Source{ get; set; }

        /// <summary>
        /// <p>Quota exceeded behavior: For Consumer, Reject (rejects requests) or AllowOverage (allows requests to exceed the quota) is supported. For ConsumerGroup, only Reject is supported.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExceedAction")]
        public string ExceedAction{ get; set; }

        /// <summary>
        /// <p>Whether cache is counted into the quota.</p><p>Enumeration values:</p><ul><li>Full: Fully counted</li><li>Exclude: Cache hits at the gateway are not counted</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CacheHitStat")]
        public string CacheHitStat{ get; set; }

        /// <summary>
        /// <p>Overage percentage for consumers. This value is fixed at 0 for Consumer groups.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExceedPercentage")]
        public ulong? ExceedPercentage{ get; set; }

        /// <summary>
        /// <p>Whether to set the overage percentage. This parameter is available only in the AllowOverage scenario for consumers. It must be set to false for Consumer groups.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SetExceedPercentage")]
        public bool? SetExceedPercentage{ get; set; }

        /// <summary>
        /// <p>Full hierarchical path of the Consumer group. This parameter is returned only when ResourceType is ConsumerGroup. If the path is unknown, an empty string is returned. This parameter is omitted for consumers.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConsumerGroupPath")]
        public string ConsumerGroupPath{ get; set; }

        /// <summary>
        /// <p>Whether the Consumer group is valid. This parameter is returned only when ResourceType is ConsumerGroup. If the group does not exist or is not active, the value is false. This parameter is different from the quota rule Enabled field. An omitted field and a false value have different meanings.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConsumerGroupActive")]
        public bool? ConsumerGroupActive{ get; set; }

        /// <summary>
        /// <p>Compatible usage field. For Cost, the value is rounded down to the nearest integer yuan. For TotalToken, the unit is token. For RequestCount, the unit is count. For precise display, use UsedExact first.</p> Returned only for actual rules that support usage query. This field can be omitted for legacy Consumer gateways and DefaultPolicy templates.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Used")]
        public long? Used{ get; set; }

        /// <summary>
        /// <p>Precise usage. For Cost, the unit is yuan, with a precision of 1e-7 yuan. For TotalToken, the unit is token. For RequestCount, the unit is count. This field is omitted if the legacy plugin does not provide a precise value, and the caller can fall back to Used. This value is already converted to the business unit, so do not divide it by ValueScale.</p> Returned only for actual rules that support usage query. This field can be omitted for legacy Consumer gateways and DefaultPolicy templates.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UsedExact")]
        public float? UsedExact{ get; set; }

        /// <summary>
        /// <p>Utilization.</p> Returned only for actual rules that support usage query. This field can be omitted for legacy Consumer gateways and DefaultPolicy templates.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UsageRate")]
        public float? UsageRate{ get; set; }

        /// <summary>
        /// <p>Alert level.</p><p>Enumeration values:</p><ul><li>Normal: normal</li><li>Warning: warning</li><li>NearLimit: near limit</li><li>Exceeded: limit exceeded</li></ul> Returned only for actual rules that support usage query. This field can be omitted for legacy Consumer gateways and DefaultPolicy templates.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AlarmLevel")]
        public string AlarmLevel{ get; set; }

        /// <summary>
        /// <p>Number of associated consumer keys. This value is fixed at 0 for Consumer group rules.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SecretKeyCount")]
        public long? SecretKeyCount{ get; set; }

        /// <summary>
        /// <p>Relationship between the resource that the rule belongs to and the current group: Self, Ancestor, Descendant, or DirectConsumer.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RelationType")]
        public string RelationType{ get; set; }

        /// <summary>
        /// <p>Directory level in the deterministic organization path, not the distance relative to the current group. For direct consumers, the level of the current group is used.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Depth")]
        public long? Depth{ get; set; }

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
        /// <p>Quota carried over to the current period. The value is 0 if carryover is not enabled, no quota is carried over in the current period, or the dimension does not support carryover.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QuotaCarryInAmount")]
        public ulong? QuotaCarryInAmount{ get; set; }

        /// <summary>
        /// <p>Effective quota for the current period, = QuotaLimit + QuotaCarryInAmount (in the AllowOverage scenario, the overage percentage is also applied). When carryover is not enabled, EffectiveLimit degrades to the effective hard limit under the current logic and is not affected.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EffectiveLimit")]
        public ulong? EffectiveLimit{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Id", this.Id);
            this.SetParamSimple(map, prefix + "ResourceType", this.ResourceType);
            this.SetParamSimple(map, prefix + "ResourceId", this.ResourceId);
            this.SetParamSimple(map, prefix + "ResourceName", this.ResourceName);
            this.SetParamSimple(map, prefix + "QuotaType", this.QuotaType);
            this.SetParamSimple(map, prefix + "PeriodUnit", this.PeriodUnit);
            this.SetParamSimple(map, prefix + "QuotaLimit", this.QuotaLimit);
            this.SetParamSimple(map, prefix + "Enabled", this.Enabled);
            this.SetParamSimple(map, prefix + "Scope", this.Scope);
            this.SetParamSimple(map, prefix + "SubResourceType", this.SubResourceType);
            this.SetParamSimple(map, prefix + "SubResourceCount", this.SubResourceCount);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "ModifyTime", this.ModifyTime);
            this.SetParamSimple(map, prefix + "Source", this.Source);
            this.SetParamSimple(map, prefix + "ExceedAction", this.ExceedAction);
            this.SetParamSimple(map, prefix + "CacheHitStat", this.CacheHitStat);
            this.SetParamSimple(map, prefix + "ExceedPercentage", this.ExceedPercentage);
            this.SetParamSimple(map, prefix + "SetExceedPercentage", this.SetExceedPercentage);
            this.SetParamSimple(map, prefix + "ConsumerGroupPath", this.ConsumerGroupPath);
            this.SetParamSimple(map, prefix + "ConsumerGroupActive", this.ConsumerGroupActive);
            this.SetParamSimple(map, prefix + "Used", this.Used);
            this.SetParamSimple(map, prefix + "UsedExact", this.UsedExact);
            this.SetParamSimple(map, prefix + "UsageRate", this.UsageRate);
            this.SetParamSimple(map, prefix + "AlarmLevel", this.AlarmLevel);
            this.SetParamSimple(map, prefix + "SecretKeyCount", this.SecretKeyCount);
            this.SetParamSimple(map, prefix + "RelationType", this.RelationType);
            this.SetParamSimple(map, prefix + "Depth", this.Depth);
            this.SetParamSimple(map, prefix + "QuotaCarryOverEnabled", this.QuotaCarryOverEnabled);
            this.SetParamSimple(map, prefix + "QuotaCarryOverLimit", this.QuotaCarryOverLimit);
            this.SetParamSimple(map, prefix + "QuotaCarryInAmount", this.QuotaCarryInAmount);
            this.SetParamSimple(map, prefix + "EffectiveLimit", this.EffectiveLimit);
        }
    }
}

