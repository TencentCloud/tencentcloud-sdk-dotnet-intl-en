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

    public class DescribeAIGWCustomGuardrailPolicyResult : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Policy ID.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PolicyId")]
        public string PolicyId{ get; set; }

        /// <summary>
        /// <p>Policy name.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// <p>Policy description.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }

        /// <summary>
        /// <p>Expected enablement status of the policy. To check whether it actually takes effect, check EffectiveEnabled and SyncStatus.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Enabled")]
        public bool? Enabled{ get; set; }

        /// <summary>
        /// <p>Current control plane calculated value. It is true when Enabled=true and SyncStatus=synced. It does not mean that a real service request has passed review, nor does it replace DP synchronization/link verification.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EffectiveEnabled")]
        public bool? EffectiveEnabled{ get; set; }

        /// <summary>
        /// <p>Review service configuration.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ServiceConfig")]
        public CustomGuardrailServiceConfig ServiceConfig{ get; set; }

        /// <summary>
        /// <p>Desensitized view for review engine authentication. Only the authentication type, Header name, and key existence status are returned. ApiKey is not returned.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AuthConfig")]
        public CustomGuardrailAuthConfig AuthConfig{ get; set; }

        /// <summary>
        /// <p>Review response determination configuration.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DecisionConfig")]
        public CustomGuardrailDecisionConfig DecisionConfig{ get; set; }

        /// <summary>
        /// <p>Processing action configuration.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BehaviorConfig")]
        public CustomGuardrailBehaviorConfig BehaviorConfig{ get; set; }

        /// <summary>
        /// <p>Filtering and sampling configuration.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FilterConfig")]
        public CustomGuardrailFilterConfig FilterConfig{ get; set; }

        /// <summary>
        /// <p>Effective scope.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Scope")]
        public CustomGuardrailScope Scope{ get; set; }

        /// <summary>
        /// <p>Binding and plugin projection information from the business resource to Kong Route. One business resource may correspond to multiple Routes.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Bindings")]
        public CustomGuardrailPolicyBinding[] Bindings{ get; set; }

        /// <summary>
        /// <p>Synchronization status. pending: pending synchronization. synced: this configuration synchronization is completed. partial: some resources failed. failed: failed. This field needs to be used together with FailedResources/SyncError. synced does not mean that end-to-end service verification is completed for all data plane instances.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SyncStatus")]
        public string SyncStatus{ get; set; }

        /// <summary>
        /// <p>Summary of configuration synchronization errors. This field may be omitted if there are no errors.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SyncError")]
        public string SyncError{ get; set; }

        /// <summary>
        /// <p>Creation time.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public string CreateTime{ get; set; }

        /// <summary>
        /// <p>Last modification time.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModificationTime")]
        public string ModificationTime{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "PolicyId", this.PolicyId);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "Description", this.Description);
            this.SetParamSimple(map, prefix + "Enabled", this.Enabled);
            this.SetParamSimple(map, prefix + "EffectiveEnabled", this.EffectiveEnabled);
            this.SetParamObj(map, prefix + "ServiceConfig.", this.ServiceConfig);
            this.SetParamObj(map, prefix + "AuthConfig.", this.AuthConfig);
            this.SetParamObj(map, prefix + "DecisionConfig.", this.DecisionConfig);
            this.SetParamObj(map, prefix + "BehaviorConfig.", this.BehaviorConfig);
            this.SetParamObj(map, prefix + "FilterConfig.", this.FilterConfig);
            this.SetParamObj(map, prefix + "Scope.", this.Scope);
            this.SetParamArrayObj(map, prefix + "Bindings.", this.Bindings);
            this.SetParamSimple(map, prefix + "SyncStatus", this.SyncStatus);
            this.SetParamSimple(map, prefix + "SyncError", this.SyncError);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "ModificationTime", this.ModificationTime);
        }
    }
}

