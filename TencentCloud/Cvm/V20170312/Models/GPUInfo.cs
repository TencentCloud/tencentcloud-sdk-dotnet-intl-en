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

namespace TencentCloud.Cvm.V20170312.Models
{
    using System.Collections.Generic;

    public class GPUInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Specifies the GPU count of the instance. a value less than 1 indicates VGPU type, and a value larger than 1 indicates GPU passthrough type.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GPUCount")]
        public float? GPUCount{ get; set; }

        /// <summary>
        /// Specifies the GPU address of the instance.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GPUId")]
        public string[] GPUId{ get; set; }

        /// <summary>
        /// Specifies the GPU type of the instance.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GPUType")]
        public string GPUType{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "GPUCount", this.GPUCount);
            this.SetParamArraySimple(map, prefix + "GPUId.", this.GPUId);
            this.SetParamSimple(map, prefix + "GPUType", this.GPUType);
        }
    }
}

