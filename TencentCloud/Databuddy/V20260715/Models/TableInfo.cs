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

    public class TableInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Table name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// Description.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Comment")]
        public string Comment{ get; set; }

        /// <summary>
        /// Field information
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Columns")]
        public ColumnInfo[] Columns{ get; set; }

        /// <summary>
        /// Attribute Value
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Properties")]
        public KVPair[] Properties{ get; set; }

        /// <summary>
        /// Partition
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Partitioning")]
        public Partitioning[] Partitioning{ get; set; }

        /// <summary>
        /// Index.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Indexes")]
        public Index[] Indexes{ get; set; }

        /// <summary>
        /// Editor.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Audit")]
        public Audit Audit{ get; set; }

        /// <summary>
        /// Table version.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TableFormat")]
        public string TableFormat{ get; set; }

        /// <summary>
        /// owner information.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MetaOwner")]
        public MetaOwner MetaOwner{ get; set; }

        /// <summary>
        /// Globally unique asset ID.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AssetGuid")]
        public string AssetGuid{ get; set; }

        /// <summary>
        /// Total number of files.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FilesCount")]
        public string FilesCount{ get; set; }

        /// <summary>
        /// Total data size.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FilesSize")]
        public string FilesSize{ get; set; }

        /// <summary>
        /// Table type
        /// 
        /// - Managed internal
        /// - External
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TableType")]
        public string TableType{ get; set; }

        /// <summary>
        /// Feature table type. Online: online table. Offline: offline table. Empty string: non-feature table.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FeatureTableType")]
        public string FeatureTableType{ get; set; }

        /// <summary>
        /// Feature table details. This parameter has a value only when `FeatureTableType` is not empty.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FeatureTableDetail")]
        public FeatureTableDetail FeatureTableDetail{ get; set; }

        /// <summary>
        /// Permissions of the current user on this entity.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PermissionDetail")]
        public PermissionDetail PermissionDetail{ get; set; }

        /// <summary>
        /// List of table-level tags. Returned only when `FetchOption.FetchTags=true` in the request. Not returned by default.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tags")]
        public CommonTagInfo[] Tags{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "Comment", this.Comment);
            this.SetParamArrayObj(map, prefix + "Columns.", this.Columns);
            this.SetParamArrayObj(map, prefix + "Properties.", this.Properties);
            this.SetParamArrayObj(map, prefix + "Partitioning.", this.Partitioning);
            this.SetParamArrayObj(map, prefix + "Indexes.", this.Indexes);
            this.SetParamObj(map, prefix + "Audit.", this.Audit);
            this.SetParamSimple(map, prefix + "TableFormat", this.TableFormat);
            this.SetParamObj(map, prefix + "MetaOwner.", this.MetaOwner);
            this.SetParamSimple(map, prefix + "AssetGuid", this.AssetGuid);
            this.SetParamSimple(map, prefix + "FilesCount", this.FilesCount);
            this.SetParamSimple(map, prefix + "FilesSize", this.FilesSize);
            this.SetParamSimple(map, prefix + "TableType", this.TableType);
            this.SetParamSimple(map, prefix + "FeatureTableType", this.FeatureTableType);
            this.SetParamObj(map, prefix + "FeatureTableDetail.", this.FeatureTableDetail);
            this.SetParamObj(map, prefix + "PermissionDetail.", this.PermissionDetail);
            this.SetParamArrayObj(map, prefix + "Tags.", this.Tags);
        }
    }
}

