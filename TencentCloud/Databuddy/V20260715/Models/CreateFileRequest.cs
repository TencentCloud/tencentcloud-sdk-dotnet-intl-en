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

namespace TencentCloud.Databuddy.V20260715.Models
{
    using System.Collections.Generic;

    public class CreateFileRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Workspace ID. Source: WorkspaceId returned by the ListWorkspaces API</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WorkspaceId")]
        public string WorkspaceId{ get; set; }

        /// <summary>
        /// <p>File name with extension, up to 255 bytes. It cannot start or end with . or .., and cannot contain spaces or control characters</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FileName")]
        public string FileName{ get; set; }

        /// <summary>
        /// <p>Parent folder path. It starts with / and does not end with /. For the root directory, pass /. Source: Path returned by the ListFiles API</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ParentFolderPath")]
        public string ParentFolderPath{ get; set; }

        /// <summary>
        /// <p>File type. Valid values: FILE (regular file/script), NOTEBOOK_FILE (Notebook), and SQL_FILE (SQL file). Corresponds to EntityType in common/domain/entity.proto</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FileType")]
        public string FileType{ get; set; }

        /// <summary>
        /// <p>File running configuration</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FileConfig")]
        public FileConfig FileConfig{ get; set; }

        /// <summary>
        /// <p>Bound BundleId. Source: BundleId returned by the ListBundles API</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BundleId")]
        public string BundleId{ get; set; }

        /// <summary>
        /// <p>Bound BundleInfo, a JSON string</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BundleInfo")]
        public string BundleInfo{ get; set; }

        /// <summary>
        /// <p>Initial file content. If not specified, default content is generated based on FileType</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Storage")]
        public FileStorage Storage{ get; set; }

        /// <summary>
        /// Whether to asynchronously decompress and create ZIP files in Storage. Default value: false. If true, the Workspace is responsible for the full lifecycle of the asynchronous job, and the response only returns job information through AsyncOperation (FileId is empty). Job progress query is implemented by the basic platform WS API and is not defined in this protocol.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExtractArchive")]
        public bool? ExtractArchive{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "WorkspaceId", this.WorkspaceId);
            this.SetParamSimple(map, prefix + "FileName", this.FileName);
            this.SetParamSimple(map, prefix + "ParentFolderPath", this.ParentFolderPath);
            this.SetParamSimple(map, prefix + "FileType", this.FileType);
            this.SetParamObj(map, prefix + "FileConfig.", this.FileConfig);
            this.SetParamSimple(map, prefix + "BundleId", this.BundleId);
            this.SetParamSimple(map, prefix + "BundleInfo", this.BundleInfo);
            this.SetParamObj(map, prefix + "Storage.", this.Storage);
            this.SetParamSimple(map, prefix + "ExtractArchive", this.ExtractArchive);
        }
    }
}

