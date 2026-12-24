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

    public class AIGWAutoRouteConfig : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Default ModelService ID that belongs to this instance. Requests are forwarded to this service when no intent is matched, the confidence is below the threshold, or recognition fails.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DefaultModelServiceId")]
        public string DefaultModelServiceId{ get; set; }

        /// <summary>
        /// <p>ModelService ID used for intent recognition at runtime. It must belong to the current gateway.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IntentModelServiceId")]
        public string IntentModelServiceId{ get; set; }

        /// <summary>
        /// <p>At least 2 rules are required. Intents cannot be duplicated, and targets must cover at least 2 different model services. The maximum number of rules is validated against the AutoRouteRuleCount quota of the gateway instance.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Rules")]
        public AIGWAutoRouteRule[] Rules{ get; set; }

        /// <summary>
        /// <p>Required for creation and modification. Valid range: 0–1.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConfidenceThreshold")]
        public float? ConfidenceThreshold{ get; set; }

        /// <summary>
        /// <p>Name of the default model service. Returned only in query responses and ignored during saving.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DefaultModelServiceName")]
        public string DefaultModelServiceName{ get; set; }

        /// <summary>
        /// <p>Name of the intent recognition model service. Returned only in query responses and ignored during saving.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IntentModelServiceName")]
        public string IntentModelServiceName{ get; set; }

        /// <summary>
        /// <p>Whether to enable intelligent compression. Defaults to false. When enabled, the platform compresses tool result content based on built-in configurations and automatically selects a compressor based on the content type. CCR can retrieve the original text. The instance must be eligible for context compression. Otherwise, OperationDenied.OperationDenied is returned. When modifying the model API, full replacement is used. If this field is not passed, it is equivalent to disabling. When the routing policy is changed to a non-AUTO policy, this feature is automatically disabled. Query returns the current switch. For the effective progress, see CompressionStatus.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CompressionEnabled")]
        public bool? CompressionEnabled{ get; set; }

        /// <summary>
        /// <p>Intelligent compression status. Read-only. Returned only in query responses and ignored during submission. Valid values: Disabled: Not enabled. Enabling: Being enabled (resource preparation and configuration delivery are in progress). Enabled: Effective. Disabling: Being disabled. Failed: Failed (see CompressionError for the reason).</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CompressionStatus")]
        public string CompressionStatus{ get; set; }

        /// <summary>
        /// <p>Reason for intelligent compression failure. Read-only. Returned only in query responses and ignored during submission. When CompressionStatus is Failed, this field contains the desensitized failure reason, up to 256 characters. Otherwise, it is an empty string.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CompressionError")]
        public string CompressionError{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "DefaultModelServiceId", this.DefaultModelServiceId);
            this.SetParamSimple(map, prefix + "IntentModelServiceId", this.IntentModelServiceId);
            this.SetParamArrayObj(map, prefix + "Rules.", this.Rules);
            this.SetParamSimple(map, prefix + "ConfidenceThreshold", this.ConfidenceThreshold);
            this.SetParamSimple(map, prefix + "DefaultModelServiceName", this.DefaultModelServiceName);
            this.SetParamSimple(map, prefix + "IntentModelServiceName", this.IntentModelServiceName);
            this.SetParamSimple(map, prefix + "CompressionEnabled", this.CompressionEnabled);
            this.SetParamSimple(map, prefix + "CompressionStatus", this.CompressionStatus);
            this.SetParamSimple(map, prefix + "CompressionError", this.CompressionError);
        }
    }
}

