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

namespace TencentCloud.Teo.V20220901.Models
{
    using System.Collections.Generic;

    public class ModifyInferenceServiceRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Site ID.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ZoneId")]
        public string ZoneId{ get; set; }

        /// <summary>
        /// <p>Inference service ID.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ServiceId")]
        public string ServiceId{ get; set; }

        /// <summary>
        /// <p>Port on which the model service listens.</p><p>Value range: [1024, 9999]</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ListenPort")]
        public long? ListenPort{ get; set; }

        /// <summary>
        /// <p>List of request paths for the inference service. A maximum of 20 paths is supported.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RequestPaths")]
        public string[] RequestPaths{ get; set; }

        /// <summary>
        /// <p>Container configuration for the inference service. Currently, only one container can be configured.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Containers")]
        public InferenceContainerConfigForModify[] Containers{ get; set; }

        /// <summary>
        /// <p>Resource configuration for the inference service.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceConfig")]
        public InferenceResourceConfigForModify ResourceConfig{ get; set; }

        /// <summary>
        /// <p>Affinity configuration for the inference service</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AffinityConfig")]
        public InferenceAffinityConfig AffinityConfig{ get; set; }

        /// <summary>
        /// <p>Description. The maximum length is 60 characters.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ZoneId", this.ZoneId);
            this.SetParamSimple(map, prefix + "ServiceId", this.ServiceId);
            this.SetParamSimple(map, prefix + "ListenPort", this.ListenPort);
            this.SetParamArraySimple(map, prefix + "RequestPaths.", this.RequestPaths);
            this.SetParamArrayObj(map, prefix + "Containers.", this.Containers);
            this.SetParamObj(map, prefix + "ResourceConfig.", this.ResourceConfig);
            this.SetParamObj(map, prefix + "AffinityConfig.", this.AffinityConfig);
            this.SetParamSimple(map, prefix + "Description", this.Description);
        }
    }
}

