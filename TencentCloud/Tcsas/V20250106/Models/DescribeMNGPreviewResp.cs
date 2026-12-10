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

    public class DescribeMNGPreviewResp : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Mini game appid.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MNPId")]
        public string MNPId{ get; set; }

        /// <summary>
        /// <p>Mini game name.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MNPName")]
        public string MNPName{ get; set; }

        /// <summary>
        /// <p>Mini game description.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MNPDesc")]
        public string MNPDesc{ get; set; }

        /// <summary>
        /// <p>Mini game version.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MNPVersion")]
        public string MNPVersion{ get; set; }

        /// <summary>
        /// <p>Mini game version description.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MNPVersionIntro")]
        public string MNPVersionIntro{ get; set; }

        /// <summary>
        /// <p>Mini game version QR code URL.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QRCodeUrl")]
        public string QRCodeUrl{ get; set; }

        /// <summary>
        /// <p>Preview path.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PreviewEntrancePath")]
        public string PreviewEntrancePath{ get; set; }

        /// <summary>
        /// <p>Information encoded in the QR code.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QRCodeContent")]
        public string QRCodeContent{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "MNPId", this.MNPId);
            this.SetParamSimple(map, prefix + "MNPName", this.MNPName);
            this.SetParamSimple(map, prefix + "MNPDesc", this.MNPDesc);
            this.SetParamSimple(map, prefix + "MNPVersion", this.MNPVersion);
            this.SetParamSimple(map, prefix + "MNPVersionIntro", this.MNPVersionIntro);
            this.SetParamSimple(map, prefix + "QRCodeUrl", this.QRCodeUrl);
            this.SetParamSimple(map, prefix + "PreviewEntrancePath", this.PreviewEntrancePath);
            this.SetParamSimple(map, prefix + "QRCodeContent", this.QRCodeContent);
        }
    }
}

