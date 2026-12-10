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

namespace TencentCloud.Scf.V20180416.Models
{
    using System.Collections.Generic;

    public class Code : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Object bucket name (enter the custom part of the bucket name without `-appid`)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CosBucketName")]
        public string CosBucketName{ get; set; }

        /// <summary>
        /// File path of code package stored in COS, which should start with “/”
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CosObjectName")]
        public string CosObjectName{ get; set; }

        /// <summary>
        /// This parameter contains a .zip file (up to 50 MB) of the function code file and its dependencies. When this API is used, the content of the .zip file needs to be Base64-encoded
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ZipFile")]
        public string ZipFile{ get; set; }

        /// <summary>
        /// COS region. For Beijing regions, you need to import `ap-beijing`. For Beijing Region 1, you need to input `ap-beijing-1`. For other regions, no import is required.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CosBucketRegion")]
        public string CosBucketRegion{ get; set; }

        /// <summary>
        /// `DemoId` is required if Demo is used for the creation.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DemoId")]
        public string DemoId{ get; set; }

        /// <summary>
        /// `TempCosObjectName` is required if TempCos is used for the creation.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TempCosObjectName")]
        public string TempCosObjectName{ get; set; }

        /// <summary>
        /// (Disused) Git address
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GitUrl")]
        public string GitUrl{ get; set; }

        /// <summary>
        /// (Disused) Git username
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GitUserName")]
        public string GitUserName{ get; set; }

        /// <summary>
        /// (Disused) Git password
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GitPassword")]
        public string GitPassword{ get; set; }

        /// <summary>
        /// (Disused) Git password after encryption. It’s usually not required.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GitPasswordSecret")]
        public string GitPasswordSecret{ get; set; }

        /// <summary>
        /// (Disused) Git branch
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GitBranch")]
        public string GitBranch{ get; set; }

        /// <summary>
        /// (Disused) Directory to the codes in the Git repository. 
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GitDirectory")]
        public string GitDirectory{ get; set; }

        /// <summary>
        /// (Disused) 
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GitCommitId")]
        public string GitCommitId{ get; set; }

        /// <summary>
        /// (Disused) Git username after encryption. It’s usually not required.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GitUserNameSecret")]
        public string GitUserNameSecret{ get; set; }

        /// <summary>
        /// TCR image configurations
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImageConfig")]
        public ImageConfig ImageConfig{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "CosBucketName", this.CosBucketName);
            this.SetParamSimple(map, prefix + "CosObjectName", this.CosObjectName);
            this.SetParamSimple(map, prefix + "ZipFile", this.ZipFile);
            this.SetParamSimple(map, prefix + "CosBucketRegion", this.CosBucketRegion);
            this.SetParamSimple(map, prefix + "DemoId", this.DemoId);
            this.SetParamSimple(map, prefix + "TempCosObjectName", this.TempCosObjectName);
            this.SetParamSimple(map, prefix + "GitUrl", this.GitUrl);
            this.SetParamSimple(map, prefix + "GitUserName", this.GitUserName);
            this.SetParamSimple(map, prefix + "GitPassword", this.GitPassword);
            this.SetParamSimple(map, prefix + "GitPasswordSecret", this.GitPasswordSecret);
            this.SetParamSimple(map, prefix + "GitBranch", this.GitBranch);
            this.SetParamSimple(map, prefix + "GitDirectory", this.GitDirectory);
            this.SetParamSimple(map, prefix + "GitCommitId", this.GitCommitId);
            this.SetParamSimple(map, prefix + "GitUserNameSecret", this.GitUserNameSecret);
            this.SetParamObj(map, prefix + "ImageConfig.", this.ImageConfig);
        }
    }
}

