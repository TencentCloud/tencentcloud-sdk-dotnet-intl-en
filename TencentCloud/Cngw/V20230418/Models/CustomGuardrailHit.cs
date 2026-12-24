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

    public class CustomGuardrailHit : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Business gateway request ID. This is not the RequestId of the current TencentCloud API response. Multiple moderation records may be generated for the same streaming business request.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RequestId")]
        public string RequestId{ get; set; }

        /// <summary>
        /// <p>Unix timestamp of the moderation record in milliseconds. Note that the StartTime/EndTime query parameters are in seconds.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Timestamp")]
        public long? Timestamp{ get; set; }

        /// <summary>
        /// <p>Gateway instance ID.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GatewayId")]
        public string GatewayId{ get; set; }

        /// <summary>
        /// <p>Policy ID.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PolicyId")]
        public string PolicyId{ get; set; }

        /// <summary>
        /// <p>Policy name.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PolicyName")]
        public string PolicyName{ get; set; }

        /// <summary>
        /// <p>Business resource type.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceType")]
        public string ResourceType{ get; set; }

        /// <summary>
        /// <p>Business resource ID.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceId")]
        public string ResourceId{ get; set; }

        /// <summary>
        /// <p>Kong Route ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RouteId")]
        public string RouteId{ get; set; }

        /// <summary>
        /// <p>Business protocol.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Protocol")]
        public string Protocol{ get; set; }

        /// <summary>
        /// <p>Moderation direction: request or response.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Direction")]
        public string Direction{ get; set; }

        /// <summary>
        /// <p>Indicates whether it is streaming review.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Streaming")]
        public bool? Streaming{ get; set; }

        /// <summary>
        /// <p>Indicates whether this moderation unit is marked as the final unit. It is not the basis for determining whether a match occurs or whether the connection ends normally.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Final")]
        public bool? Final{ get; set; }

        /// <summary>
        /// <p>Normalized moderation decision, which can be allow, block, replace, or error. It is not an arbitrary value of the original custom field. In observe mode, hit decisions can still be recorded.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Decision")]
        public string Decision{ get; set; }

        /// <summary>
        /// <p>Policy configuration action.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConfiguredAction")]
        public string ConfiguredAction{ get; set; }

        /// <summary>
        /// <p>Policy processing result of this moderation record, such as allow, block, replace, or error. It must be analyzed together with Decision, ConfiguredAction, and ErrorCode. The record does not mean that the client has successfully received all responses.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EffectiveAction")]
        public string EffectiveAction{ get; set; }

        /// <summary>
        /// <p>Whether the content is rewritten.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Rewritten")]
        public bool? Rewritten{ get; set; }

        /// <summary>
        /// <p>Whether the request or response is blocked.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Blocked")]
        public bool? Blocked{ get; set; }

        /// <summary>
        /// <p>Indicates whether this moderation record is degraded due to fail-open. If true, the content cannot be considered as having passed moderation.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Downgraded")]
        public bool? Downgraded{ get; set; }

        /// <summary>
        /// <p>HTTP status code of the review service.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProviderStatusCode")]
        public long? ProviderStatusCode{ get; set; }

        /// <summary>
        /// <p>Duration of this review call, in milliseconds, which can include decimals. It is not the total model request duration or the client's time to first token.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LatencyMs")]
        public float? LatencyMs{ get; set; }

        /// <summary>
        /// <p>Stable error code.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ErrorCode")]
        public string ErrorCode{ get; set; }

        /// <summary>
        /// <p>Review reason or error summary.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Reason")]
        public string Reason{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
            this.SetParamSimple(map, prefix + "Timestamp", this.Timestamp);
            this.SetParamSimple(map, prefix + "GatewayId", this.GatewayId);
            this.SetParamSimple(map, prefix + "PolicyId", this.PolicyId);
            this.SetParamSimple(map, prefix + "PolicyName", this.PolicyName);
            this.SetParamSimple(map, prefix + "ResourceType", this.ResourceType);
            this.SetParamSimple(map, prefix + "ResourceId", this.ResourceId);
            this.SetParamSimple(map, prefix + "RouteId", this.RouteId);
            this.SetParamSimple(map, prefix + "Protocol", this.Protocol);
            this.SetParamSimple(map, prefix + "Direction", this.Direction);
            this.SetParamSimple(map, prefix + "Streaming", this.Streaming);
            this.SetParamSimple(map, prefix + "Final", this.Final);
            this.SetParamSimple(map, prefix + "Decision", this.Decision);
            this.SetParamSimple(map, prefix + "ConfiguredAction", this.ConfiguredAction);
            this.SetParamSimple(map, prefix + "EffectiveAction", this.EffectiveAction);
            this.SetParamSimple(map, prefix + "Rewritten", this.Rewritten);
            this.SetParamSimple(map, prefix + "Blocked", this.Blocked);
            this.SetParamSimple(map, prefix + "Downgraded", this.Downgraded);
            this.SetParamSimple(map, prefix + "ProviderStatusCode", this.ProviderStatusCode);
            this.SetParamSimple(map, prefix + "LatencyMs", this.LatencyMs);
            this.SetParamSimple(map, prefix + "ErrorCode", this.ErrorCode);
            this.SetParamSimple(map, prefix + "Reason", this.Reason);
        }
    }
}

