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

    public class CloudNativeAPIGatewayLLMModelAPI : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>ModelAPI ID.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Id")]
        public string Id{ get; set; }

        /// <summary>
        /// <p>Creation time.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public string CreateTime{ get; set; }

        /// <summary>
        /// <p>Modification time.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModifyTime")]
        public string ModifyTime{ get; set; }

        /// <summary>
        /// <p>Unique identifier name of the AI gateway LLM model API. Format: 2 to 50 characters, supporting letters, digits, and underscores.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// <p>Specifies the business scenario to be selected. Valid value: Chat.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SceneType")]
        public string SceneType{ get; set; }

        /// <summary>
        /// <p>Request protocol corresponding to the business scenario. Valid value: OpenAI (Currently, only OpenAI is supported).</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RequestProtocol")]
        public string RequestProtocol{ get; set; }

        /// <summary>
        /// <p>List of routes.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RouteList")]
        public DefaultKongRoute[] RouteList{ get; set; }

        /// <summary>
        /// <p>Specifies the unified prefix for the API. Format: It starts with a slash (/) and can contain letters, digits, and hyphens.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BasePath")]
        public string BasePath{ get; set; }

        /// <summary>
        /// <p>Path simplification.<br>When enabled: client request path -> remove Base Path -> the backend receives a simplified path.<br>When disabled: client request path -> passed to the backend in full.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StripPath")]
        public bool? StripPath{ get; set; }

        /// <summary>
        /// <p>Description of the ModelAPI.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }

        /// <summary>
        /// <p>ModelService ID.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelServiceId")]
        public string ModelServiceId{ get; set; }

        /// <summary>
        /// <p>ModelService name.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelServiceName")]
        public string ModelServiceName{ get; set; }

        /// <summary>
        /// <p>ModelService routing policy (how to route to the ModelService).</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelServiceRoute")]
        public CloudNativeAPIGatewayLLMModelServiceRoute ModelServiceRoute{ get; set; }

        /// <summary>
        /// <p>HTTP request header matching rule, used to route to different ModelServices based on request headers.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MatchHeaders")]
        public AIGWKVMatch[] MatchHeaders{ get; set; }

        /// <summary>
        /// <p>Whether to enable cross-service fallback.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnableCrossServiceFallback")]
        public bool? EnableCrossServiceFallback{ get; set; }

        /// <summary>
        /// <p>Cross-service fallback configuration details.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CrossServiceFallbackConfig")]
        public AIGWCrossServiceFallbackConfig CrossServiceFallbackConfig{ get; set; }

        /// <summary>
        /// <p>Whether to display the ModelAPI.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DescribeCloudNativeAPIGatewayLLMModelAPI")]
        public bool? DescribeCloudNativeAPIGatewayLLMModelAPI{ get; set; }

        /// <summary>
        /// <p>Tag.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TagFilter")]
        public AIGWTagFilter TagFilter{ get; set; }

        /// <summary>
        /// <p>Log display-related switches.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LogConfig")]
        public AIGWLogConfig LogConfig{ get; set; }

        /// <summary>
        /// <p>Log data masking rule.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LogDesensitizeConfig")]
        public AIGWLogDesensitizeConfig LogDesensitizeConfig{ get; set; }

        /// <summary>
        /// <p>Forwarding data masking rule.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ForwardDesensitizeConfig")]
        public AIGWForwardDesensitizeConfig ForwardDesensitizeConfig{ get; set; }

        /// <summary>
        /// <p>Upper limit of rerank documents.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaxDocumentsConfig")]
        public AIGWRerankMaxDocumentsConfig MaxDocumentsConfig{ get; set; }

        /// <summary>
        /// <p>Sensitive word routing configuration.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SensitiveWordRoute")]
        public AIGWSensitiveWordRoute SensitiveWordRoute{ get; set; }

        /// <summary>
        /// <p>Consumer group model scope.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConsumerGroupModelScopes")]
        public AIGWAuthModelScopeItem[] ConsumerGroupModelScopes{ get; set; }

        /// <summary>
        /// <p>Model scope inherited by the consumer.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConsumerInheritModelScope")]
        public AIGWConsumerModelScope ConsumerInheritModelScope{ get; set; }

        /// <summary>
        /// <p>Consumer model scope.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConsumerDirectModelScopes")]
        public AIGWAuthModelScopeItem[] ConsumerDirectModelScopes{ get; set; }

        /// <summary>
        /// <p>Consumer key model scope.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SecretKeyModelScopes")]
        public AIGWAuthModelScopeItem[] SecretKeyModelScopes{ get; set; }

        /// <summary>
        /// <p>Request priority configuration.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PriorityScheduleConfig")]
        public AIGWPriorityScheduleConfig PriorityScheduleConfig{ get; set; }

        /// <summary>
        /// <p>Whether the ModelAPI supports debugging in Playground.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PlaygroundAvailable")]
        public bool? PlaygroundAvailable{ get; set; }

        /// <summary>
        /// <p>Entry model name routing rule currently configured for the model API. It matches the name or alias in ModelNames based on the top-level model field in the request body. If not configured, this entry routing rule is not enabled.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelNameRoute")]
        public AIGWModelNameRoute ModelNameRoute{ get; set; }

        /// <summary>
        /// <p>Top-level standard model name currently configured for the single-model API. It applies only to the associated TIONE model service. If empty, it is not configured. In multi-model scenarios, the standard model name is returned in each route or fallback entry.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StandardModelName")]
        public string StandardModelName{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Id", this.Id);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "ModifyTime", this.ModifyTime);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "SceneType", this.SceneType);
            this.SetParamSimple(map, prefix + "RequestProtocol", this.RequestProtocol);
            this.SetParamArrayObj(map, prefix + "RouteList.", this.RouteList);
            this.SetParamSimple(map, prefix + "BasePath", this.BasePath);
            this.SetParamSimple(map, prefix + "StripPath", this.StripPath);
            this.SetParamSimple(map, prefix + "Description", this.Description);
            this.SetParamSimple(map, prefix + "ModelServiceId", this.ModelServiceId);
            this.SetParamSimple(map, prefix + "ModelServiceName", this.ModelServiceName);
            this.SetParamObj(map, prefix + "ModelServiceRoute.", this.ModelServiceRoute);
            this.SetParamArrayObj(map, prefix + "MatchHeaders.", this.MatchHeaders);
            this.SetParamSimple(map, prefix + "EnableCrossServiceFallback", this.EnableCrossServiceFallback);
            this.SetParamObj(map, prefix + "CrossServiceFallbackConfig.", this.CrossServiceFallbackConfig);
            this.SetParamSimple(map, prefix + "DescribeCloudNativeAPIGatewayLLMModelAPI", this.DescribeCloudNativeAPIGatewayLLMModelAPI);
            this.SetParamObj(map, prefix + "TagFilter.", this.TagFilter);
            this.SetParamObj(map, prefix + "LogConfig.", this.LogConfig);
            this.SetParamObj(map, prefix + "LogDesensitizeConfig.", this.LogDesensitizeConfig);
            this.SetParamObj(map, prefix + "ForwardDesensitizeConfig.", this.ForwardDesensitizeConfig);
            this.SetParamObj(map, prefix + "MaxDocumentsConfig.", this.MaxDocumentsConfig);
            this.SetParamObj(map, prefix + "SensitiveWordRoute.", this.SensitiveWordRoute);
            this.SetParamArrayObj(map, prefix + "ConsumerGroupModelScopes.", this.ConsumerGroupModelScopes);
            this.SetParamObj(map, prefix + "ConsumerInheritModelScope.", this.ConsumerInheritModelScope);
            this.SetParamArrayObj(map, prefix + "ConsumerDirectModelScopes.", this.ConsumerDirectModelScopes);
            this.SetParamArrayObj(map, prefix + "SecretKeyModelScopes.", this.SecretKeyModelScopes);
            this.SetParamObj(map, prefix + "PriorityScheduleConfig.", this.PriorityScheduleConfig);
            this.SetParamSimple(map, prefix + "PlaygroundAvailable", this.PlaygroundAvailable);
            this.SetParamObj(map, prefix + "ModelNameRoute.", this.ModelNameRoute);
            this.SetParamSimple(map, prefix + "StandardModelName", this.StandardModelName);
        }
    }
}

