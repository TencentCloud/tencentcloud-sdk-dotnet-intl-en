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

namespace TencentCloud.Emr.V20190103.Models
{
    using System.Collections.Generic;

    public class GooseFSVolume : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Storage volume name.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VolumeName")]
        public string VolumeName{ get; set; }

        /// <summary>
        /// <p>GooseFS instance ID.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClusterId")]
        public string ClusterId{ get; set; }

        /// <summary>
        /// <p>GooseFS namespace.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Namespace")]
        public string Namespace{ get; set; }

        /// <summary>
        /// <p>Mount path in the namespace.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubPath")]
        public string SubPath{ get; set; }

        /// <summary>
        /// <p>FuseVERSION description.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FuseVersion")]
        public string FuseVersion{ get; set; }

        /// <summary>
        /// <p>Client version description, for example, GOOSE-1.5.2.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClientVersion")]
        public string ClientVersion{ get; set; }

        /// <summary>
        /// <p>Default mount parameter.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MountOptions")]
        public string MountOptions{ get; set; }

        /// <summary>
        /// <p>Default JVM parameter.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("JvmOptions")]
        public string JvmOptions{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "VolumeName", this.VolumeName);
            this.SetParamSimple(map, prefix + "ClusterId", this.ClusterId);
            this.SetParamSimple(map, prefix + "Namespace", this.Namespace);
            this.SetParamSimple(map, prefix + "SubPath", this.SubPath);
            this.SetParamSimple(map, prefix + "FuseVersion", this.FuseVersion);
            this.SetParamSimple(map, prefix + "ClientVersion", this.ClientVersion);
            this.SetParamSimple(map, prefix + "MountOptions", this.MountOptions);
            this.SetParamSimple(map, prefix + "JvmOptions", this.JvmOptions);
        }
    }
}

