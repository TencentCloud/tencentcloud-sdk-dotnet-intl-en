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

    public class InferenceService : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Inference service ID.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ServiceId")]
        public string ServiceId{ get; set; }

        /// <summary>
        /// <p>Inference service name.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// <p>Description.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }

        /// <summary>
        /// <p>Model service listening port.</p><p>Value range: [1024, 9999]</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ListenPort")]
        public long? ListenPort{ get; set; }

        /// <summary>
        /// <p>List of request paths for the inference service. A maximum of 20 paths is supported.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RequestPaths")]
        public string[] RequestPaths{ get; set; }

        /// <summary>
        /// <p>Container configuration of the inference service.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Containers")]
        public InferenceContainerConfig[] Containers{ get; set; }

        /// <summary>
        /// <p>Resource configuration of the inference service.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceConfig")]
        public InferenceResourceConfig ResourceConfig{ get; set; }

        /// <summary>
        /// <p>Affinity configuration of the inference service.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AffinityConfig")]
        public InferenceAffinityConfig AffinityConfig{ get; set; }

        /// <summary>
        /// <p>Inference service status, including the following: <li>Deploying: Deploying;</li><li>Running: Running;</li><li>Stopping: Stopping;</li><li>Stopped: Stopped;</li><li>Exception: Exception;</li><li>Banned: Banned.</li></p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public string Status{ get; set; }

        /// <summary>
        /// <p>Scaling status. Valid values: <li>Normal: Running stably, with no ongoing scaling operations;</li><li>ScalingOut: Scaling out;</li><li>ScalingIn: Scaling in.</li></p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ScalingStatus")]
        public string ScalingStatus{ get; set; }

        /// <summary>
        /// <p>Number of currently running instances.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CurrentInstanceCount")]
        public long? CurrentInstanceCount{ get; set; }

        /// <summary>
        /// <p>Inference access address. You can access the underlying model for inference through this link.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InferenceURL")]
        public string InferenceURL{ get; set; }

        /// <summary>
        /// <p>Creation time, in <a href="https://www.tencentcloud.com/document/product/266/11732?from_cn_redirect=1#I">ISO date format</a>.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public string CreateTime{ get; set; }

        /// <summary>
        /// <p>Last modified time, in <a href="https://www.tencentcloud.com/document/product/266/11732?from_cn_redirect=1#I">ISO date format</a>.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpdateTime")]
        public string UpdateTime{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ServiceId", this.ServiceId);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "Description", this.Description);
            this.SetParamSimple(map, prefix + "ListenPort", this.ListenPort);
            this.SetParamArraySimple(map, prefix + "RequestPaths.", this.RequestPaths);
            this.SetParamArrayObj(map, prefix + "Containers.", this.Containers);
            this.SetParamObj(map, prefix + "ResourceConfig.", this.ResourceConfig);
            this.SetParamObj(map, prefix + "AffinityConfig.", this.AffinityConfig);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "ScalingStatus", this.ScalingStatus);
            this.SetParamSimple(map, prefix + "CurrentInstanceCount", this.CurrentInstanceCount);
            this.SetParamSimple(map, prefix + "InferenceURL", this.InferenceURL);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "UpdateTime", this.UpdateTime);
        }
    }
}

