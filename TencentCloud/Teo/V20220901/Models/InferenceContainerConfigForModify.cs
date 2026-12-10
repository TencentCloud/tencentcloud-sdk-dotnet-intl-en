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

    public class InferenceContainerConfigForModify : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Image type. Valid values: <li>TCR: Image from Tencent Cloud Container Registry.</li></p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImageType")]
        public string ImageType{ get; set; }

        /// <summary>
        /// <p>TCR image repository information. Required when ImageType is TCR.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TcrRepositoryConfig")]
        public InferenceTCRRepositoryConfig TcrRepositoryConfig{ get; set; }

        /// <summary>
        /// <p>Command executed at container startup. If not specified, the Entrypoint/CMD of the image is used by default. A maximum of 1024 characters is supported.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StartupCommand")]
        public string StartupCommand{ get; set; }

        /// <summary>
        /// <p>Environment variables for the container runtime. A maximum of 50 variables is supported.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnvironmentVariables")]
        public InferenceEnvironmentVariable[] EnvironmentVariables{ get; set; }

        /// <summary>
        /// <p>Container health check configuration.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HealthCheckConfig")]
        public InferenceHealthCheckConfig HealthCheckConfig{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ImageType", this.ImageType);
            this.SetParamObj(map, prefix + "TcrRepositoryConfig.", this.TcrRepositoryConfig);
            this.SetParamSimple(map, prefix + "StartupCommand", this.StartupCommand);
            this.SetParamArrayObj(map, prefix + "EnvironmentVariables.", this.EnvironmentVariables);
            this.SetParamObj(map, prefix + "HealthCheckConfig.", this.HealthCheckConfig);
        }
    }
}

