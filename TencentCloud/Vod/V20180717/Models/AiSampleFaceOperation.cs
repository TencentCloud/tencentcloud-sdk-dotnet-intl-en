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

namespace TencentCloud.Vod.V20180717.Models
{
    using System.Collections.Generic;

    public class AiSampleFaceOperation : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Operation type. Available values: add, delete, reset. The reset operation will clear the existing face data of the person and add the face data specified by FaceContents.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Type")]
        public string Type{ get; set; }

        /// <summary>
        /// <p>Human face ID set. This field is required when Type is delete.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FaceIds")]
        public string[] FaceIds{ get; set; }

        /// <summary>
        /// <p>Collection of strings after the face image is <a href="https://tools.ietf.org/html/rfc4648">Base64</a>-encoded. Only jpeg and png image formats are supported.</p><li>This field is required when Type is add or reset.</li><li>Array length limit: 5 images.</li>Note: The image must be a relatively clear photo of a single person's front face, with pixels not less than 200*200.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FaceContents")]
        public string[] FaceContents{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Type", this.Type);
            this.SetParamArraySimple(map, prefix + "FaceIds.", this.FaceIds);
            this.SetParamArraySimple(map, prefix + "FaceContents.", this.FaceContents);
        }
    }
}

