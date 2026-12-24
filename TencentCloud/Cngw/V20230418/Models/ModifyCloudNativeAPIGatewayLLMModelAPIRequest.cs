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

    public class ModifyCloudNativeAPIGatewayLLMModelAPIRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Gateway ID.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GatewayId")]
        public string GatewayId{ get; set; }

        /// <summary>
        /// <p>ModelAPI ID, which is a globally unique identifier.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelAPIId")]
        public string ModelAPIId{ get; set; }

        /// <summary>
        /// <p>Model API name, containing up to 60 characters.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// <p>Unified prefix path (optional). For example, /v1/openai.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BasePath")]
        public string BasePath{ get; set; }

        /// <summary>
        /// <p>Model API description, containing up to 200 characters.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }

        /// <summary>
        /// <p>List of associated ModelService IDs, 1 to 10 items. When modifying ModelService routes, you must pass in both non-empty ListModelServiceId and ModelServiceRoute, or omit both fields at the same time.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ListModelServiceId")]
        public string[] ListModelServiceId{ get; set; }

        /// <summary>
        /// <p>Multi-model service routing policy. AUTO intelligent compression is controlled by AutoRouteConfig.CompressionEnabled. Route modification is a full replacement, and if this switch is not passed, intelligent compression is considered disabled. When modifying ModelService routes, you must pass in both ModelServiceRoute and non-empty ListModelServiceId, or omit both fields at the same time.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelServiceRoute")]
        public CloudNativeAPIGatewayLLMModelServiceRoute ModelServiceRoute{ get; set; }

        /// <summary>
        /// <p>Header route matching rule. Currently, only Operator=exact is supported.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MatchHeaders")]
        public AIGWKVMatch[] MatchHeaders{ get; set; }

        /// <summary>
        /// <p>Full final state configuration for matching the model API by the top-level model field in the request body. To retain the current value, you must submit the complete object. Omission or null indicates clearing.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelNameRoute")]
        public AIGWModelNameRoute ModelNameRoute{ get; set; }

        /// <summary>
        /// <p>Whether to enable cross-service Fallback.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnableCrossServiceFallback")]
        public bool? EnableCrossServiceFallback{ get; set; }

        /// <summary>
        /// <p>Cross-service Fallback configuration. Required when EnableCrossServiceFallback=true.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CrossServiceFallbackConfig")]
        public AIGWCrossServiceFallbackConfig CrossServiceFallbackConfig{ get; set; }

        /// <summary>
        /// <p>Tag filtering policy. Requires gateway version 3.9.4 or later.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TagFilter")]
        public AIGWTagFilter TagFilter{ get; set; }

        /// <summary>
        /// <p>Log output configuration. Requires gateway version 3.9.4 or later.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LogConfig")]
        public AIGWLogConfig LogConfig{ get; set; }

        /// <summary>
        /// <p>Configuration for the maximum document count limit in the AI Gateway Rerank scenario.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaxDocumentsConfig")]
        public AIGWRerankMaxDocumentsConfig MaxDocumentsConfig{ get; set; }

        /// <summary>
        /// Sensitive information routing configuration. PolicyIds can select up to 10 unique content security policies that are enabled and whose effective scope covers this model API.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SensitiveWordRoute")]
        public AIGWSensitiveWordRoute SensitiveWordRoute{ get; set; }

        /// <summary>
        /// <p>Request priority configuration.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PriorityScheduleConfig")]
        public AIGWPriorityScheduleConfig PriorityScheduleConfig{ get; set; }

        /// <summary>
        /// <p>Top-level standard model name of a single-model API. If not passed, the original value is retained. Pass an empty string to clear it, or pass a non-empty string to set a new value. It can be set only in single-model scenarios. If a top-level standard model name is already configured, clear this field before switching to multi-model routing. It can be configured only for TIONE model services. A non-empty value can contain up to 256 bytes and supports Chinese characters, English letters, digits, underscores, and hyphens. It must start with a Chinese character, English letter, or digit. Different model APIs within the same gateway cannot use the same standard model name. If the same model service is configured in multiple places within the same model API, the standard model name must be consistent.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StandardModelName")]
        public string StandardModelName{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "GatewayId", this.GatewayId);
            this.SetParamSimple(map, prefix + "ModelAPIId", this.ModelAPIId);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "BasePath", this.BasePath);
            this.SetParamSimple(map, prefix + "Description", this.Description);
            this.SetParamArraySimple(map, prefix + "ListModelServiceId.", this.ListModelServiceId);
            this.SetParamObj(map, prefix + "ModelServiceRoute.", this.ModelServiceRoute);
            this.SetParamArrayObj(map, prefix + "MatchHeaders.", this.MatchHeaders);
            this.SetParamObj(map, prefix + "ModelNameRoute.", this.ModelNameRoute);
            this.SetParamSimple(map, prefix + "EnableCrossServiceFallback", this.EnableCrossServiceFallback);
            this.SetParamObj(map, prefix + "CrossServiceFallbackConfig.", this.CrossServiceFallbackConfig);
            this.SetParamObj(map, prefix + "TagFilter.", this.TagFilter);
            this.SetParamObj(map, prefix + "LogConfig.", this.LogConfig);
            this.SetParamObj(map, prefix + "MaxDocumentsConfig.", this.MaxDocumentsConfig);
            this.SetParamObj(map, prefix + "SensitiveWordRoute.", this.SensitiveWordRoute);
            this.SetParamObj(map, prefix + "PriorityScheduleConfig.", this.PriorityScheduleConfig);
            this.SetParamSimple(map, prefix + "StandardModelName", this.StandardModelName);
        }
    }
}

