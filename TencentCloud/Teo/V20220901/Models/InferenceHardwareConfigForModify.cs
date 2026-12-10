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

    public class InferenceHardwareConfigForModify : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Number of CPU cores allocated to a single instance of the inference service. Currently, only integer values are supported.</p><p>If not specified, no modification is made.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CPUNum")]
        public float? CPUNum{ get; set; }

        /// <summary>
        /// <p>Memory size allocated to a single instance of the inference service.</p><p>Unit: MB</p><p>If not specified, no modification is made. If specified, it must be an integer multiple of <code>1024</code>.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MemSize")]
        public long? MemSize{ get; set; }

        /// <summary>
        /// <p>Ephemeral disk size allocated to a single instance of the inference service.</p><p>Unit: MB</p><p>If not specified, no modification is made. If specified, it must be an integer multiple of <code>1024</code>.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DiskSize")]
        public long? DiskSize{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "CPUNum", this.CPUNum);
            this.SetParamSimple(map, prefix + "MemSize", this.MemSize);
            this.SetParamSimple(map, prefix + "DiskSize", this.DiskSize);
        }
    }
}

