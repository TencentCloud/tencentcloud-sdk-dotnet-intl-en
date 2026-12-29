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

namespace TencentCloud.Csip.V20221121.Models
{
    using System.Collections.Generic;

    public class ImageSensitiveFileDetail : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Image Id.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Id")]
        public ulong? Id{ get; set; }

        /// <summary>
        /// <p>Sensitive file path.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FilePath")]
        public string FilePath{ get; set; }

        /// <summary>
        /// <p>Sensitive file name.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FileName")]
        public string FileName{ get; set; }

        /// <summary>
        /// <p>md5 of the sensitive file.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FileMd5")]
        public string FileMd5{ get; set; }

        /// <summary>
        /// <p>Image layer Id.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LayerId")]
        public string LayerId{ get; set; }

        /// <summary>
        /// <p>Hit rule category.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Category")]
        public string[] Category{ get; set; }

        /// <summary>
        /// <p>Risk level.</p><p>Valid values:</p><ul><li>1: Low risk</li><li>2: Medium risk</li><li>3: High risk</li><li>4: Critical risk</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Level")]
        public string Level{ get; set; }

        /// <summary>
        /// <p>Time when the risk is first detected.</p><p>Format: YYYY-MM-DD hh:mm:ss</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FirstFoundTime")]
        public string FirstFoundTime{ get; set; }

        /// <summary>
        /// <p>Time when the risk is last detected.</p><p>Format: YYYY-MM-DD hh:mm:ss</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LatestFoundTime")]
        public string LatestFoundTime{ get; set; }

        /// <summary>
        /// <p>Sensitive file hit details.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MatchDetails")]
        public ImageSensitiveFileMatchDetail[] MatchDetails{ get; set; }

        /// <summary>
        /// <p>Sensitive file aggregation id.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SecretFileAggId")]
        public string SecretFileAggId{ get; set; }

        /// <summary>
        /// <p>Number of affected repository images.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AffectedRegistryImageCount")]
        public ulong? AffectedRegistryImageCount{ get; set; }

        /// <summary>
        /// <p>Number of affected CICD images.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AffectedCICDImageCount")]
        public ulong? AffectedCICDImageCount{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Id", this.Id);
            this.SetParamSimple(map, prefix + "FilePath", this.FilePath);
            this.SetParamSimple(map, prefix + "FileName", this.FileName);
            this.SetParamSimple(map, prefix + "FileMd5", this.FileMd5);
            this.SetParamSimple(map, prefix + "LayerId", this.LayerId);
            this.SetParamArraySimple(map, prefix + "Category.", this.Category);
            this.SetParamSimple(map, prefix + "Level", this.Level);
            this.SetParamSimple(map, prefix + "FirstFoundTime", this.FirstFoundTime);
            this.SetParamSimple(map, prefix + "LatestFoundTime", this.LatestFoundTime);
            this.SetParamArrayObj(map, prefix + "MatchDetails.", this.MatchDetails);
            this.SetParamSimple(map, prefix + "SecretFileAggId", this.SecretFileAggId);
            this.SetParamSimple(map, prefix + "AffectedRegistryImageCount", this.AffectedRegistryImageCount);
            this.SetParamSimple(map, prefix + "AffectedCICDImageCount", this.AffectedCICDImageCount);
        }
    }
}

