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

namespace TencentCloud.Tcsas.V20250106.Models
{
    using System.Collections.Generic;

    public class CreateMNPVersionRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Mini-program appid.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MNPId")]
        public string MNPId{ get; set; }

        /// <summary>
        /// <p>Version number.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MNPVersion")]
        public string MNPVersion{ get; set; }

        /// <summary>
        /// <p>URL of the mini program file exported from the IDE and uploaded to the file server.<p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FileUrl")]
        public string FileUrl{ get; set; }

        /// <summary>
        /// <p>Platform ID.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PlatformId")]
        public string PlatformId{ get; set; }

        /// <summary>
        /// <p>Version description.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MNPVersionIntro")]
        public string MNPVersionIntro{ get; set; }

        /// <summary>
        /// <p>Version type. Valid values: 1: Debug version; 2: Development version. Default value: 2.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VersionType")]
        public long? VersionType{ get; set; }

        /// <summary>
        /// <p>Compilation conditions.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CompileCondition")]
        public string CompileCondition{ get; set; }

        /// <summary>
        /// <p>Compilation configuration.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CompileConfig")]
        public string CompileConfig{ get; set; }

        /// <summary>
        /// <p>CICD ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PipelineId")]
        public string PipelineId{ get; set; }

        /// <summary>
        /// <p>Internal file URL.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FileInnerUrl")]
        public string FileInnerUrl{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "MNPId", this.MNPId);
            this.SetParamSimple(map, prefix + "MNPVersion", this.MNPVersion);
            this.SetParamSimple(map, prefix + "FileUrl", this.FileUrl);
            this.SetParamSimple(map, prefix + "PlatformId", this.PlatformId);
            this.SetParamSimple(map, prefix + "MNPVersionIntro", this.MNPVersionIntro);
            this.SetParamSimple(map, prefix + "VersionType", this.VersionType);
            this.SetParamSimple(map, prefix + "CompileCondition", this.CompileCondition);
            this.SetParamSimple(map, prefix + "CompileConfig", this.CompileConfig);
            this.SetParamSimple(map, prefix + "PipelineId", this.PipelineId);
            this.SetParamSimple(map, prefix + "FileInnerUrl", this.FileInnerUrl);
        }
    }
}

