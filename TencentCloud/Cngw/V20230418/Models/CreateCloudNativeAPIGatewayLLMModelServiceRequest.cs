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

    public class CreateCloudNativeAPIGatewayLLMModelServiceRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Gateway ID.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GatewayId")]
        public string GatewayId{ get; set; }

        /// <summary>
        /// <p>Service name, containing up to 60 characters, including Chinese characters, uppercase and lowercase English letters, digits, and separators ("-" and "_"). It cannot start with a digit or separator, or end with a separator.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// <p>Service type. Currently, only LLMService is supported. Enumeration values: LLMService: Large language model service.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ServiceType")]
        public string ServiceType{ get; set; }

        /// <summary>
        /// <p>Specifies the model provider to be selected. Options: OpenAI, Anthropic, Azure OpenAI, and so on.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelProvider")]
        public string ModelProvider{ get; set; }

        /// <summary>
        /// <p>API protocol standard, which varies dynamically by vendor: OpenAI -> OpenAI/v1, Anthropic -> Anthropic/v1, and so on.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelProtocol")]
        public string ModelProtocol{ get; set; }

        /// <summary>
        /// <p>Model selection method. Options: Specify (specified model), and PassThrough (pass-through request model).</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelSelector")]
        public string ModelSelector{ get; set; }

        /// <summary>
        /// <p>Authentication token issued by the LLM vendor.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SecretKeyIds")]
        public string[] SecretKeyIds{ get; set; }

        /// <summary>
        /// <p>Default model. This parameter is required when the model selection method is `Specify`.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DefaultModel")]
        public string DefaultModel{ get; set; }

        /// <summary>
        /// <p>Whether to enable model downgrade. It is required when the model selection method is Specify.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnableModelFallback")]
        public bool? EnableModelFallback{ get; set; }

        /// <summary>
        /// <p>Fallback model rule that can be configured. This field is required when EnableSpecifyModelFallbackxa0 is set to true.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelFallbackRule")]
        public CloudNativeAPIGatewayLLMModelFallbackRule ModelFallbackRule{ get; set; }

        /// <summary>
        /// <p>Whether to enable model parameter validation and validate the model parameter passed by the client. This field is required when the model selection mode is PassThrough.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnableModelParamCheck")]
        public bool? EnableModelParamCheck{ get; set; }

        /// <summary>
        /// <p>Model validation information. It is required when EnableModelParamCheckxa0 is set to true.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelParamCheckRule")]
        public CloudNativeAPIGatewayLLMModelParamCheckInfo ModelParamCheckRule{ get; set; }

        /// <summary>
        /// <p>Description.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }

        /// <summary>
        /// <p>Custom url of the service provider.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpstreamURL")]
        public string UpstreamURL{ get; set; }

        /// <summary>
        /// <p>Connection timeout period. Value range: [1, 3600000]. Unit: Milliseconds. Default value: 10000.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConnectTimeout")]
        public long? ConnectTimeout{ get; set; }

        /// <summary>
        /// <p>Write timeout period. Value range: [1, 3600000]. Unit: Milliseconds. Default value: 60000.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WriteTimeout")]
        public long? WriteTimeout{ get; set; }

        /// <summary>
        /// <p>Read timeout period. Value range: [1, 3600000]. Unit: Milliseconds. Default value: 60000.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ReadTimeout")]
        public long? ReadTimeout{ get; set; }

        /// <summary>
        /// <p>Number of retries. Value range: [0, 5]. Unit: count. Default value: 0.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Retries")]
        public long? Retries{ get; set; }

        /// <summary>
        /// <p>Path concatenation mode. Valid values: FixedPath: fixed address; AutoConcat: automatic concatenation.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpstreamUrlMode")]
        public string UpstreamUrlMode{ get; set; }

        /// <summary>
        /// <p>sni</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SNI")]
        public string SNI{ get; set; }

        /// <summary>
        /// <p>Model service-level quota limit (RPM/TPM). Requires gateway version 3.9.4 or later.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QuotaLimit")]
        public AIGWLLMQuotaLimit QuotaLimit{ get; set; }

        /// <summary>
        /// <p>Tag.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tags")]
        public string[] Tags{ get; set; }

        /// <summary>
        /// <p>Parameter rewrite rule.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelRewriteRules")]
        public AIGWModelRewriteRule[] ModelRewriteRules{ get; set; }

        /// <summary>
        /// <p>Custom model provider name.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CustomProviderName")]
        public string CustomProviderName{ get; set; }

        /// <summary>
        /// <p>Custom model provider ID.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CustomProviderId")]
        public string CustomProviderId{ get; set; }

        /// <summary>
        /// <p>External service source ID.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExternalInstanceId")]
        public string ExternalInstanceId{ get; set; }

        /// <summary>
        /// <p>Other parameters.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExtParams")]
        public KeyValue[] ExtParams{ get; set; }

        /// <summary>
        /// <p>Key rotation switch.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("KeyRotationEnabled")]
        public bool? KeyRotationEnabled{ get; set; }

        /// <summary>
        /// <p>Key rotation period. Unit: Days.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("KeyRotationPeriodDays")]
        public ulong? KeyRotationPeriodDays{ get; set; }

        /// <summary>
        /// <p>Source service ID.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SourceId")]
        public string SourceId{ get; set; }

        /// <summary>
        /// <p>Namespace.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Namespace")]
        public string Namespace{ get; set; }

        /// <summary>
        /// <p>Service name.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ServiceName")]
        public string ServiceName{ get; set; }

        /// <summary>
        /// <p>Protocol type, such as OpenAI and Custom.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Protocol")]
        public string Protocol{ get; set; }

        /// <summary>
        /// <p>CLB configuration.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LoadBalanceConfig")]
        public AIGWLoadBalanceConfig LoadBalanceConfig{ get; set; }

        /// <summary>
        /// <p>Intelligent CLB configuration.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SmartBalance")]
        public AIGWSmartBalanceConfig SmartBalance{ get; set; }

        /// <summary>
        /// <p>Content length limit configuration.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LengthLimitConfig")]
        public AIGWLengthLimitConfig LengthLimitConfig{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "GatewayId", this.GatewayId);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "ServiceType", this.ServiceType);
            this.SetParamSimple(map, prefix + "ModelProvider", this.ModelProvider);
            this.SetParamSimple(map, prefix + "ModelProtocol", this.ModelProtocol);
            this.SetParamSimple(map, prefix + "ModelSelector", this.ModelSelector);
            this.SetParamArraySimple(map, prefix + "SecretKeyIds.", this.SecretKeyIds);
            this.SetParamSimple(map, prefix + "DefaultModel", this.DefaultModel);
            this.SetParamSimple(map, prefix + "EnableModelFallback", this.EnableModelFallback);
            this.SetParamObj(map, prefix + "ModelFallbackRule.", this.ModelFallbackRule);
            this.SetParamSimple(map, prefix + "EnableModelParamCheck", this.EnableModelParamCheck);
            this.SetParamObj(map, prefix + "ModelParamCheckRule.", this.ModelParamCheckRule);
            this.SetParamSimple(map, prefix + "Description", this.Description);
            this.SetParamSimple(map, prefix + "UpstreamURL", this.UpstreamURL);
            this.SetParamSimple(map, prefix + "ConnectTimeout", this.ConnectTimeout);
            this.SetParamSimple(map, prefix + "WriteTimeout", this.WriteTimeout);
            this.SetParamSimple(map, prefix + "ReadTimeout", this.ReadTimeout);
            this.SetParamSimple(map, prefix + "Retries", this.Retries);
            this.SetParamSimple(map, prefix + "UpstreamUrlMode", this.UpstreamUrlMode);
            this.SetParamSimple(map, prefix + "SNI", this.SNI);
            this.SetParamObj(map, prefix + "QuotaLimit.", this.QuotaLimit);
            this.SetParamArraySimple(map, prefix + "Tags.", this.Tags);
            this.SetParamArrayObj(map, prefix + "ModelRewriteRules.", this.ModelRewriteRules);
            this.SetParamSimple(map, prefix + "CustomProviderName", this.CustomProviderName);
            this.SetParamSimple(map, prefix + "CustomProviderId", this.CustomProviderId);
            this.SetParamSimple(map, prefix + "ExternalInstanceId", this.ExternalInstanceId);
            this.SetParamArrayObj(map, prefix + "ExtParams.", this.ExtParams);
            this.SetParamSimple(map, prefix + "KeyRotationEnabled", this.KeyRotationEnabled);
            this.SetParamSimple(map, prefix + "KeyRotationPeriodDays", this.KeyRotationPeriodDays);
            this.SetParamSimple(map, prefix + "SourceId", this.SourceId);
            this.SetParamSimple(map, prefix + "Namespace", this.Namespace);
            this.SetParamSimple(map, prefix + "ServiceName", this.ServiceName);
            this.SetParamSimple(map, prefix + "Protocol", this.Protocol);
            this.SetParamObj(map, prefix + "LoadBalanceConfig.", this.LoadBalanceConfig);
            this.SetParamObj(map, prefix + "SmartBalance.", this.SmartBalance);
            this.SetParamObj(map, prefix + "LengthLimitConfig.", this.LengthLimitConfig);
        }
    }
}

