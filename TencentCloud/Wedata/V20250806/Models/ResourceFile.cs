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

namespace TencentCloud.Wedata.V20250806.Models
{
    using System.Collections.Generic;

    public class ResourceFile : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Project ID.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProjectId")]
        public string ProjectId{ get; set; }

        /// <summary>
        /// Resource file ID.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceId")]
        public string ResourceId{ get; set; }

        /// <summary>
        /// Resource file name.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceName")]
        public string ResourceName{ get; set; }

        /// <summary>
        /// Source file path.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LocalPath")]
        public string LocalPath{ get; set; }

        /// <summary>
        /// Specifies the COS storage path of the resource object.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RemotePath")]
        public string RemotePath{ get; set; }

        /// <summary>
        /// Specifies the resource file type.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FileExtensionType")]
        public string FileExtensionType{ get; set; }

        /// <summary>
        /// Resource size
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Size")]
        public string Size{ get; set; }

        /// <summary>
        /// Creator user ID 
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreatorUserUin")]
        public string CreatorUserUin{ get; set; }

        /// <summary>
        /// Creator name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreatorUserName")]
        public string CreatorUserName{ get; set; }

        /// <summary>
        /// Last updated username.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpdateUserName")]
        public string UpdateUserName{ get; set; }

        /// <summary>
        /// Last updated user ID.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpdateUserUin")]
        public string UpdateUserUin{ get; set; }

        /// <summary>
        /// COS bucket.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BucketName")]
        public string BucketName{ get; set; }

        /// <summary>
        /// COS region
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CosRegion")]
        public string CosRegion{ get; set; }

        /// <summary>
        /// Specifies the resource source mode.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceSourceMode")]
        public string ResourceSourceMode{ get; set; }

        /// <summary>
        /// Local project ID.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BundleId")]
        public string BundleId{ get; set; }

        /// <summary>
        /// Local project information.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BundleInfo")]
        public string BundleInfo{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ProjectId", this.ProjectId);
            this.SetParamSimple(map, prefix + "ResourceId", this.ResourceId);
            this.SetParamSimple(map, prefix + "ResourceName", this.ResourceName);
            this.SetParamSimple(map, prefix + "LocalPath", this.LocalPath);
            this.SetParamSimple(map, prefix + "RemotePath", this.RemotePath);
            this.SetParamSimple(map, prefix + "FileExtensionType", this.FileExtensionType);
            this.SetParamSimple(map, prefix + "Size", this.Size);
            this.SetParamSimple(map, prefix + "CreatorUserUin", this.CreatorUserUin);
            this.SetParamSimple(map, prefix + "CreatorUserName", this.CreatorUserName);
            this.SetParamSimple(map, prefix + "UpdateUserName", this.UpdateUserName);
            this.SetParamSimple(map, prefix + "UpdateUserUin", this.UpdateUserUin);
            this.SetParamSimple(map, prefix + "BucketName", this.BucketName);
            this.SetParamSimple(map, prefix + "CosRegion", this.CosRegion);
            this.SetParamSimple(map, prefix + "ResourceSourceMode", this.ResourceSourceMode);
            this.SetParamSimple(map, prefix + "BundleId", this.BundleId);
            this.SetParamSimple(map, prefix + "BundleInfo", this.BundleInfo);
        }
    }
}

