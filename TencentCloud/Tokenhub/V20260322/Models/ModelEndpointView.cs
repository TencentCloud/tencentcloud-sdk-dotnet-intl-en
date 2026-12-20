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

namespace TencentCloud.Tokenhub.V20260322.Models
{
    using System.Collections.Generic;

    public class ModelEndpointView : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Inference service ID. The default gateway creation ID is identical to the model ID; console custom inference services start with ep-.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EndpointId")]
        public string EndpointId{ get; set; }

        /// <summary>
        /// <p>Inference service name. It is the same as ModelId when inactive.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EndpointName")]
        public string EndpointName{ get; set; }

        /// <summary>
        /// <p>Model ID.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelId")]
        public string ModelId{ get; set; }

        /// <summary>
        /// <p>Model id alias list</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExtraModelIds")]
        public string[] ExtraModelIds{ get; set; }

        /// <summary>
        /// <p>Model name.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelName")]
        public string ModelName{ get; set; }

        /// <summary>
        /// <p>Status. Valid values: ACTIVE (running), INACTIVE (stopped).</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public string Status{ get; set; }

        /// <summary>
        /// <p>Model status</p><p>Enumeration values:</p><ul><li>online: online</li><li>pre-offline: pre-offline</li><li>discontinued: stop new purchases</li><li>maintenance: maintaining</li><li>offline: offline</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelStatus")]
        public string ModelStatus{ get; set; }

        /// <summary>
        /// <p>Model billing unit (model dimension attribute, different from billing mode ChargeType). Values: TOKEN, COUNT, CREDIT, PICTURE. Empty when inactive.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelChargeUnit")]
        public string ModelChargeUnit{ get; set; }

        /// <summary>
        /// <p>Service type. Fixed as TEXT_GENERATION (text generation).</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ServiceType")]
        public string ServiceType{ get; set; }

        /// <summary>
        /// <p>Billing mode. Parameter Value: FREE (FREE trial), TOKEN (billing by TOKEN). Empty when inactive.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ChargeType")]
        public string ChargeType{ get; set; }

        /// <summary>
        /// <p>Whether postpaid mode is enabled. true means enabled, and false means not enabled. false when inactive.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PaymentEnabled")]
        public bool? PaymentEnabled{ get; set; }

        /// <summary>
        /// <p>Billing detailed information, JSON format string, including free quota amount and other information. Empty when inactive.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ChargeDetail")]
        public string ChargeDetail{ get; set; }

        /// <summary>
        /// <p>Stop reason. Returned when the status is INACTIVE. Values: FREE_QUOTA_EXHAUSTED (free quota exhausted), NO_FREE_PACKAGE (no available free package), INSUFFICIENT_BALANCE (insufficient balance), BILLING_ISOLATED (account arrears isolation), INTERNAL_ERROR (internal error).</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StopReason")]
        public string StopReason{ get; set; }

        /// <summary>
        /// <p>rpm limit of the inference service. If not set, it is shown based on the model-dimensional rpm limit.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RPM")]
        public long? RPM{ get; set; }

        /// <summary>
        /// <p>tpm limit of the inference service. If not set, it is shown based on the model dimension tpm limit.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TPM")]
        public long? TPM{ get; set; }

        /// <summary>
        /// <p>Model icon.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelImage")]
        public ModelImage ModelImage{ get; set; }

        /// <summary>
        /// <p>Model decommissioning time. When Status=pre-offline, the model decommissioning time will be configured.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OfflineAt")]
        public string OfflineAt{ get; set; }

        /// <summary>
        /// <p>Cessation of purchase time</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DiscontinuedAt")]
        public string DiscontinuedAt{ get; set; }

        /// <summary>
        /// <p>Whether to participate in nighttime discounts. true means the access point participates in nighttime period discount pricing, and false means it does not.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NightDiscountEnabled")]
        public bool? NightDiscountEnabled{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "EndpointId", this.EndpointId);
            this.SetParamSimple(map, prefix + "EndpointName", this.EndpointName);
            this.SetParamSimple(map, prefix + "ModelId", this.ModelId);
            this.SetParamArraySimple(map, prefix + "ExtraModelIds.", this.ExtraModelIds);
            this.SetParamSimple(map, prefix + "ModelName", this.ModelName);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "ModelStatus", this.ModelStatus);
            this.SetParamSimple(map, prefix + "ModelChargeUnit", this.ModelChargeUnit);
            this.SetParamSimple(map, prefix + "ServiceType", this.ServiceType);
            this.SetParamSimple(map, prefix + "ChargeType", this.ChargeType);
            this.SetParamSimple(map, prefix + "PaymentEnabled", this.PaymentEnabled);
            this.SetParamSimple(map, prefix + "ChargeDetail", this.ChargeDetail);
            this.SetParamSimple(map, prefix + "StopReason", this.StopReason);
            this.SetParamSimple(map, prefix + "RPM", this.RPM);
            this.SetParamSimple(map, prefix + "TPM", this.TPM);
            this.SetParamObj(map, prefix + "ModelImage.", this.ModelImage);
            this.SetParamSimple(map, prefix + "OfflineAt", this.OfflineAt);
            this.SetParamSimple(map, prefix + "DiscontinuedAt", this.DiscontinuedAt);
            this.SetParamSimple(map, prefix + "NightDiscountEnabled", this.NightDiscountEnabled);
        }
    }
}

