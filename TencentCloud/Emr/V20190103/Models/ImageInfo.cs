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

    public class ImageInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Image region.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Region")]
        public string Region{ get; set; }

        /// <summary>
        /// TCR instance ID.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RegistryId")]
        public string RegistryId{ get; set; }

        /// <summary>
        /// Domain name.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DomainName")]
        public string DomainName{ get; set; }

        /// <summary>
        /// Namespace.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NamespaceName")]
        public string NamespaceName{ get; set; }

        /// <summary>
        /// Image repository name.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RepositoryName")]
        public string RepositoryName{ get; set; }

        /// <summary>
        /// Image version.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImageVersion")]
        public string ImageVersion{ get; set; }

        /// <summary>
        /// Image pull policy.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImagePullPolicy")]
        public string ImagePullPolicy{ get; set; }

        /// <summary>
        /// Image address.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Image")]
        public string Image{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Region", this.Region);
            this.SetParamSimple(map, prefix + "RegistryId", this.RegistryId);
            this.SetParamSimple(map, prefix + "DomainName", this.DomainName);
            this.SetParamSimple(map, prefix + "NamespaceName", this.NamespaceName);
            this.SetParamSimple(map, prefix + "RepositoryName", this.RepositoryName);
            this.SetParamSimple(map, prefix + "ImageVersion", this.ImageVersion);
            this.SetParamSimple(map, prefix + "ImagePullPolicy", this.ImagePullPolicy);
            this.SetParamSimple(map, prefix + "Image", this.Image);
        }
    }
}

